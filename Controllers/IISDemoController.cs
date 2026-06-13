using Microsoft.AspNetCore.Mvc;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class IISDemoController : ControllerBase
    {
        [HttpGet]
        public string SayHiIIS()
        {
            return "Hello IIS new";
        }

        [Route("demo.htm")]
        [HttpGet]
        public string SayHiIIS2(string orderNbr)
        {
            if (orderNbr=="1")
            {
                return "null";
            }
            return $"Hello IIS {orderNbr}";
        }
    }
}



