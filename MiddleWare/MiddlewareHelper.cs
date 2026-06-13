using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;

using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

using HttpCollection.Common;

namespace HttpCollection.MiddleWare
{
    public static class MiddlewareHelper
    {
        /// <summary>
        /// 日志记录，原始http请求
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
        /// <summary>
        /// 签名校验中间件
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseSignatureValidation(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SignatureValidationMiddleware>();
        }
        /// <summary>
        /// swagger接口文档登录验证中间件
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="segments">匹配管道标识，注意包含左斜杠，匹配的是：开始的路径</param>
        /// <returns></returns>
        public static IApplicationBuilder UseBasicAuthMiddleware(this IApplicationBuilder builder,string segments,string userName,string password)
        {
            return builder.UseMiddleware<BasicAuthMiddleware>(segments,userName,password);
        }

        /// <summary>
        /// 异常处理中间件
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseExceptionHandlerMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlerMiddleware>();
        }

        /// <summary>
        /// Add exception handling
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public static void UseCustomExceptionHandler(this IApplicationBuilder application)
        {
            //or use special exception handler
            //特别注意：这里的路径一定需要返回页面内容信息
            application.UseExceptionHandler("/error/handle-error");
            //log errors
            application.UseExceptionHandler(handler =>
            {
                handler.Run(context =>
                {
                    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                    if (exception == null)
                        return Task.CompletedTask;

                    try
                    {
                        // deal exception
                        NLogUtil.WriteFileLog(NLog.LogLevel.Fatal, LogType.Middleware, "error", "test", exception);
                    }
                    finally
                    {
                        //rethrow the exception to show the error page
                        ExceptionDispatchInfo.Throw(exception);
                    }

                    return Task.CompletedTask;
                });
            });
        }
        /// <summary>
        /// 幂等性token使用
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseIdempotencyMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<IdempotencyMiddleware>();
        }

        public static IApplicationBuilder UseStaticFileCors(this IApplicationBuilder builder, string[] allowedOrigins, string[] corsPaths)
        {
            return builder.UseMiddleware<StaticFileCorsMiddleware>(allowedOrigins, corsPaths);
        }
    }
}
