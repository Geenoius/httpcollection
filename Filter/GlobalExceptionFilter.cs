using HttpCollection.Common;
using HttpCollection.Model;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

using System.Net;
using System.Threading.Tasks;

namespace HttpCollection.Filter
{
    /// <summary>
    /// 接口全局异常错误日志,必须使用Newtonsoft接入，不然会出现，序列化json异常
    /// 内置的system.text.json无法进行此类数据的自动序列化处理
    /// </summary>
    public class GlobalExceptionFilter : IAsyncExceptionFilter
    {

        public Task OnExceptionAsync(ExceptionContext context)
        {
            NLogUtil.WriteAll(NLog.LogLevel.Error, LogType.ApiRequest, "全局异常", "全局异常", context.Exception);

            //尝试获取到，请求进来的参数信息
            var jm = new ApiResponse();
            // 如果异常没有被处理则进行处理
            if (context.ExceptionHandled == false)
            {
                var status = HttpStatusCode.InternalServerError;
                jm.methodDescription = "system-error";
                jm.code = (int)status;
                jm.msg = "系统异常，请查看错误描述并进行解决。";
                jm.data = context.Exception;
            }
            context.ExceptionHandled = true;
            context.Result = new ObjectResult(jm);
            return Task.CompletedTask;
        }
    }
}
