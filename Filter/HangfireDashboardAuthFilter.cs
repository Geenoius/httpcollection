using System;
using System.Net.Http.Headers;
using System.Text;

using Hangfire.Dashboard;

namespace HttpCollection.Filter
{
    /// <summary>
    /// Hangfire仪表板授权过滤器
    /// </summary>
    public class HangfireDashboardAuthFilter : IDashboardAuthorizationFilter
    {
        private readonly string _username;
        private readonly string _password;

        public HangfireDashboardAuthFilter(string username, string password)
        {
            _username = username;
            _password = password;
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // 获取Authorization头
            string header = httpContext.Request.Headers["Authorization"];

            if (!string.IsNullOrEmpty(header))
            {
                var authValues = AuthenticationHeaderValue.Parse(header);

                if ("Basic".Equals(authValues.Scheme, StringComparison.OrdinalIgnoreCase))
                {
                    var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authValues.Parameter));
                    var parts = credentials.Split(':', 2);

                    if (parts.Length == 2 && parts[0] == _username && parts[1] == _password)
                    {
                        return true;
                    }
                }
            }

            // 如果验证失败，返回401未授权状态码
            httpContext.Response.StatusCode = 401;
            httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire Dashboard\"";
            return false;
        }
    }
}
