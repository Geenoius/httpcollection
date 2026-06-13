using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Text;
using HttpCollection.Model;

namespace HttpCollection.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class HttpRequestController : Controller
    {
        private readonly ILogger<HttpRequestController> _logger;

        public HttpRequestController(ILogger<HttpRequestController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult SayHi(string x)
        {
            var a = 1;
            var b = 0;
            var c = a / b;
            //throw new System.Exception("error");
            return Json(new HttpRequestModel.WxPayResponse
            {
                PayInfo = new HttpRequestModel.Person { Age = 10, Name = "jack" },
                msg = "erero",
                isSuccess = true
            });
        }

        /// <summary>
        /// 获取原始的httprequest请求信息，通过这个值进行判断，如何进行程序内部映射
        /// 【都支持直接的实体进行映射处理-混合实体也是可以的，但是对应的字段属性不能重复，不然解析会异常】
        /// 1. ?xxx=343,  querystring, 可以使用特性，也可以不使用，直接变量名或者实体接收就行
        /// 2. body->wwww.urlencode或者formdata-> 程序内部只能使用：【fromform】进行接收，当然可以用变量名或者实体
        /// 3. body-> raw方式（payload)， 程序里：默认没有其他的Formater指定转换的话，只能是json(application/json)才能自动映射，通过【FromBody】
        /// 4. 可以混合使用特性进行组装一个实体信息，比如：header+body这种，类似的其他方式
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetRequestInfo()
        {
            var x = HttpContext.Request;

            var str = new StringBuilder();
            if (x?.Headers != null)
            {
                foreach (var item in x.Headers)
                {
                    str.Append($"header-{item.Key}:{item.Value},");
                }
            }

            if (x?.QueryString != null)
            {
                var mkk = x.QueryString.ToUriComponent();
                str.Append($"x.QueryString:{x.QueryString.ToString()},");
            }

            if (x?.Body != null && x.ContentLength > 0)
            {
                var stream = new StreamReader(Request.Body);
                string body = stream.ReadToEndAsync().GetAwaiter().GetResult();
                str.Append($"x.Body:{body},");
            }

            str.Append($"x.Content-type:{x.ContentType}");
            _logger.LogInformation($"GetRequestInfo-{str.ToString()}");
            return Content(str.ToString());
        }

        /*
curl --request POST \
  --url 'http://localhost:5000/api/http-request/get-request-info-mix?Host=fromquerystring' \
  --header 'KToken: fromHeader' \
  --header 'content-type: multipart/form-data' \
  --form NickName=fromForm
*/
        /// <summary>
        /// 混合实体接收示例,如果已经指定了映射类别，那么body部分的数据获取，就没有意义了
        /// </summary>
        /// <param name="testName"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetRequestInfoMix([FromForm] HttpRequestModel.DemoOne demoOne
            , [FromQuery] HttpRequestModel.DemoHeader demoHeader
            , [FromHeader] string KToken)
        {
            var x = HttpContext.Request;
            var m = x.Headers["Host"];
            var str = new StringBuilder();

            return Content(str.ToString());
        }

        /// <summary>
        /// 【error示例】，由于接收变量名和属性名称重复，所以无法进行正常映射
        /// </summary>
        /// <param name="testName"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetRequestInfoErrorEg([FromForm] HttpRequestModel.TestMap testName)
        {
            var x = HttpContext.Request;

            var str = new StringBuilder();

            //读取Header
            if (x?.Headers != null)
            {
                str.Append($"x.Headers:{x.Headers.ToString()},");
            }

            if (x?.QueryString != null)
            {
                str.Append($"x.QueryString:{x.QueryString.ToString()},");
            }

            if (x?.Body != null && x.ContentLength > 0)
            {
                var stream = new StreamReader(Request.Body);
                string body = stream.ReadToEndAsync().GetAwaiter().GetResult();
                str.Append($"x.Body:{body},");
            }

            str.Append($"x.Content-type:{x.ContentType}");

            return Content(str.ToString());
        }

        [HttpPost]
        public IActionResult GetPostFromPostman([FromBody] HttpRequestModel.TestMap testMap)
        {
            return Json(testMap);
        }

        /// <summary>
        /// 根据Httpcontext获取真实的ip地址信息，包括nginx的代理部署
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string GetRealRemoteIP()
        {
            var rlt = string.Empty;
            // 从 X-Forwarded-For 头中获取 IP 地址
            string xForwardedForHeader = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrEmpty(xForwardedForHeader))
            {
                // X-Forwarded-For 头可能包含多个 IP 地址，以逗号分隔
                string[] ipAddresses = xForwardedForHeader.Split(',');
                string clientIpAddress = ipAddresses.FirstOrDefault()?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(clientIpAddress))
                {
                    rlt = clientIpAddress;
                }
            }
            else
            {
                // 如果 X-Forwarded-For 头不存在，则使用 RemoteIpAddress

                string ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                if (!string.IsNullOrEmpty(ipAddress))
                    rlt = ipAddress;
            }

            return rlt;
        }

        [HttpGet]
        public string GetDbById(int id)
        {
            var tmp = typeof(HttpRequestModel.Category);
            var tmpx = Activator.CreateInstance(tmp);

            var constring ="xxx";
            using (var con = new SqlConnection(constring))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = $"select * from [dbo].[Category] where Id={id}";


                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    foreach (var item in tmp.GetProperties())
                    {
                        var xx = reader[item.Name];
                        item.SetValue(tmpx, reader[item.Name]);
                    }
                }
            }

            var x = tmp;
            return string.Empty;
        }
    }
}