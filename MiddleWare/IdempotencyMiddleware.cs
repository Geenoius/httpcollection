using Microsoft.AspNetCore.Http;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HttpCollection.MiddleWare
{
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Dictionary<string, bool> _usedTokens = new Dictionary<string, bool>();

        public IdempotencyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
           
            if (context.Request.Path.Equals("/index.html") || context.Request.Path.Equals("/v1/api-docs"))
            {
                await _next(context);
                return;
            }
            // 从请求头中获取令牌
            var token = context.Request.Headers["Idempotency-Token"].FirstOrDefault();
            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Missing idempotency token.");
                return;
            }

            if (_usedTokens.ContainsKey(token))
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("Request already processed.");
                return;
            }

            _usedTokens[token] = true;
            await _next(context);
        }
    }
}
