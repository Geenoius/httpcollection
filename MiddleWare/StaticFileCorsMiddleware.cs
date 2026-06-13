using Microsoft.AspNetCore.Http;

using System;
using System.Linq;
using System.Threading.Tasks;

namespace HttpCollection.MiddleWare
{
    public class StaticFileCorsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _allowedOrigins;
        private readonly string[] _corsPaths;

        public StaticFileCorsMiddleware(RequestDelegate next, string[] allowedOrigins, string[] corsPaths)
        {
            _next = next;
            _allowedOrigins = allowedOrigins ?? Array.Empty<string>();
            _corsPaths = corsPaths ?? Array.Empty<string>();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value;

            if (!string.IsNullOrEmpty(path) && _corsPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                var origin = context.Request.Headers["Origin"].ToString();

                if (!string.IsNullOrEmpty(origin) && _allowedOrigins.Contains(origin))
                {
                    context.Response.Headers["Access-Control-Allow-Origin"] = origin;
                    context.Response.Headers["Access-Control-Allow-Methods"] = "GET, HEAD, OPTIONS";
                    context.Response.Headers["Access-Control-Allow-Headers"] = "*";
                    context.Response.Headers["Access-Control-Max-Age"] = "86400";

                    if (context.Request.Method == "OPTIONS")
                    {
                        context.Response.StatusCode = 204;
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}
