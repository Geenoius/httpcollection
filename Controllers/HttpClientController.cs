using System.Net.Http;
using System.Threading.Tasks;
using HttpCollection.Common;
using Microsoft.AspNetCore.Mvc;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HttpClientController : ControllerBase
    {
       private readonly DemoHttpClient _demoHttpClient;

       public HttpClientController(DemoHttpClient demoHttpClient)
       {
            _demoHttpClient = demoHttpClient;
       }
       [HttpGet]
       public async Task<string> Hi()
       {
            return await _demoHttpClient.GetAsync("https://www.baidu.com");
       }
       [HttpPost]
       public async Task<string> PostHttpRequestFormUrlEncode()
       {
            var serverUrl = AppSettings.appConfig("SelfServerUrl");
            var rps =await _demoHttpClient.PostFromUrlEncodeAsync($"{serverUrl}/api/http-request/get-request-info");
            return rps;
       }
       [HttpPost]
       public async Task<string> PostHttpRequestJson()
       {
            var serverUrl = AppSettings.appConfig("SelfServerUrl");
            var rps =await _demoHttpClient.PostJsonAsync($"{serverUrl}/api/http-request/get-request-info");
            return rps;
       }
       [HttpPost]
       public async Task<string> PostHttpRequestJsonWithHeader()
       {
            var serverUrl = AppSettings.appConfig("SelfServerUrl");
            var rps =await _demoHttpClient.PostJsonWithHeaderAsync($"{serverUrl}/api/http-request/get-request-info");
            return rps;
       }
    }
}