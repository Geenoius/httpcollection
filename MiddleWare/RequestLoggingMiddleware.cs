using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using HttpCollection.Common;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace HttpCollection.MiddleWare
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        // 构造函数注入下一个中间件和日志器
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // 1. 启用请求体缓冲（允许多次读取流）
                context.Request.EnableBuffering();

                // 2. 构建请求信息字符串
                var requestInfo = new StringBuilder();
                requestInfo.Append("===== 客户端原始HTTP请求信息 =====");

                // 基础请求信息（方法、URL、协议）
                requestInfo.Append($"请求方法: {context.Request.Method}");
                requestInfo.Append($"请求URL: {context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}");
                requestInfo.Append($"协议版本: {context.Request.Protocol}");

                // 客户端IP（注意：如果有反向代理/nginx，需要配置转发头才能拿到真实IP）
                requestInfo.Append($"客户端IP: {context.Connection.RemoteIpAddress}");

                // QueryString参数
                requestInfo.Append("--- QueryString参数 ---");
                foreach (var query in context.Request.Query)
                {
                    requestInfo.Append($"{query.Key}: {string.Join(",", query.Value)}");
                }

                // 请求头信息
                requestInfo.Append("--- 请求头信息 ---");
                foreach (var header in context.Request.Headers)
                {
                    // 排除敏感头（可选，比如Authorization）
                    if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                    {
                        requestInfo.Append($"{header.Key}: [已脱敏]");
                    }
                    else
                    {
                        requestInfo.Append($"{header.Key}: {header.Value}");
                    }
                }

                // 请求体信息（仅非GET请求，因为GET无请求体）
                if (context.Request.ContentLength > 0 && !context.Request.Method.Equals("GET", StringComparison.OrdinalIgnoreCase))
                {
                    requestInfo.Append("--- 请求体内容 ---");
                    // 重置流位置到起始处，确保读取完整内容
                    context.Request.Body.Position = 0;
                    // 读取请求体（使用StreamReader，编码默认UTF-8，可根据实际调整）
                    using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
                    {
                        var body = await reader.ReadToEndAsync();
                        requestInfo.Append(body);
                        // 读取后重置流位置，保证后续中间件/控制器能正常读取
                        context.Request.Body.Position = 0;
                    }
                }

                requestInfo.Append("===== 请求信息结束 =====");

                // 3. 输出日志（可写入文件、数据库，或直接控制台）
                NLogUtil.WriteFileLog(NLog.LogLevel.Info, LogType.Other, "Request", requestInfo.ToString());

                // 4. 调用下一个中间件
                await _next(context);
            }
            catch (Exception ex)
            {
                NLogUtil.WriteFileLog(NLog.LogLevel.Error, LogType.Other, "Request-Exception", "捕获请求信息时发生异常", ex);
                // 确保异常不阻断请求流程
                await _next(context);
            }
        }
    }
}
