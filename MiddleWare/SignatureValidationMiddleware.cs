using HttpCollection.Attributes;
using HttpCollection.Common.ApiSignatureDemo.Utils.ApiSignatureDemo.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpCollection.MiddleWare
{
    /// <summary>
    /// API签名验证中间件
    /// </summary>
    public class SignatureValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SignatureValidationMiddleware> _logger;

        public SignatureValidationMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            ILogger<SignatureValidationMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 检查当前请求是否标记了[RequireSignature]特性
            if (IsRequireSignature(context))
            {
                // 1. 获取请求头参数
                var appId = context.Request.Headers["APP-ID"].FirstOrDefault();
                var timestamp = context.Request.Headers["TIME-STAMP"].FirstOrDefault();
                var sign = context.Request.Headers["SIGN"].FirstOrDefault();

                // 2. 读取请求体（需要启用可重读）
                context.Request.EnableBuffering();
                string requestBody;
                using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    requestBody = await reader.ReadToEndAsync();
                    // 重置流位置，保证后续中间件能正常读取
                    context.Request.Body.Position = 0;
                }

                try
                {
                    // 3. 从配置获取对应AppId的AppKey（实际项目中建议从数据库/配置中心获取）
                    var appKey = _configuration[$"ApiKeys:{appId}"];
                    if (string.IsNullOrEmpty(appKey))
                    {
                        await ReturnErrorResponse(context, "无效的AppId");
                        return;
                    }

                    // 4. 验证签名
                    var (isValid, errorMsg) = SignatureUtils.ValidateSign(appId, timestamp, sign, requestBody, appKey);
                    if (!isValid)
                    {
                        _logger.LogWarning("签名验证失败：{ErrorMsg}，AppId：{AppId}", errorMsg, appId);
                        await ReturnErrorResponse(context, errorMsg);
                        return;
                    }
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, "签名验证过程出错");
                    await ReturnErrorResponse(context, "签名验证过程出错");
                    return;
                }
            }

            // 签名验证通过或不需要签名校验，继续处理请求
            await _next(context);
        }

        /// <summary>
        /// 检查当前请求是否需要签名校验
        /// </summary>
        private bool IsRequireSignature(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint == null)
            {
                return false;
            }

            // 检查方法或控制器上是否有[RequireSignature]特性
            return endpoint.Metadata.GetMetadata<RequireSignatureAttribute>() != null;
        }

        /// <summary>
        /// 返回错误响应
        /// </summary>
        private async Task ReturnErrorResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var errorResponse = new
            {
                Code = 401,
                Message = message,
                Success = false
            };
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }

}
