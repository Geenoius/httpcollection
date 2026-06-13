using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class IdempotencyController : ControllerBase
    {
        [HttpPost]
        public string SayHiFromIdem()
        {
            return "hello kkk";
        }
    }
}
