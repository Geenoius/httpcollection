using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using System;
using System.IO;
using System.Threading.Tasks;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StreamDemoController : ControllerBase
    {
        private readonly IWebHostEnvironment _hostEnvironment;

        public StreamDemoController(IWebHostEnvironment hostEnvironment)
        {
            _hostEnvironment = hostEnvironment;
        }
        [HttpPost]
        public async Task TestPost()
        {
            string filePath = Path.Combine(_hostEnvironment.WebRootPath,"error.html");
            Response.ContentType = "application/octet-stream";
            var reader = new StreamReader(filePath);
            var buffer = new Memory<char>(new char[5]);
            int writeLength = 0;
            //每次读取5个字符写入到流中
            while ((writeLength = await reader.ReadBlockAsync(buffer)) > 0)
            {
                if (writeLength < buffer.Length)
                {
                    buffer = buffer[..writeLength];
                }
                await Response.WriteAsync(buffer.ToString());
                await Task.Delay(100);
            }
        }
    }
}
