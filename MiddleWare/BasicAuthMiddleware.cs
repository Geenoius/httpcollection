using Microsoft.AspNetCore.Http;

using System;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace HttpCollection.MiddleWare
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _pathPrefix;
        private readonly string _username;
        private readonly string _password;

        public BasicAuthMiddleware(RequestDelegate next, string pathPrefix, string username, string password)
        {
            _next = next;
            _pathPrefix = pathPrefix;
            _username = username;
            _password = password;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Path.StartsWithSegments(_pathPrefix))
            {
                await _next(context);
                return;
            }

            var authHeader = context.Request.Headers["Authorization"];
            if (authHeader.Count > 0 && authHeader[0].StartsWith("Basic "))
            {
                var encodedCredentials = authHeader[0].Substring("Basic ".Length).Trim();
                var decodedCredentials = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(encodedCredentials));
                var credentials = decodedCredentials.Split(':');

                if (credentials.Length == 2 && credentials[0] == _username && credentials[1] == _password)
                {
                    await _next(context);
                    return;
                }
            }

            context.Response.StatusCode = 401;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Protected Area\"";
        }
    }
}
