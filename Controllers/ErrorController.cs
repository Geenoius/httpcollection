using Microsoft.AspNetCore.Mvc;

using System;
using System.Drawing;

namespace HttpCollection.Controllers
{
    [ApiController]
    public class ErrorController : ControllerBase
    {
        public ErrorController()
        {

        }
        [HttpGet]
        [Route("/error")]
        public IActionResult Error()
        {
            using var bmp = new Bitmap(100, 100);
            Console.WriteLine("✅  GDI+ 初始化成功！");
            return File("error.html","text/html");
        }
    }
}
