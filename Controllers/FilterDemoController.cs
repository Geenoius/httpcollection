using Microsoft.AspNetCore.Mvc;

namespace HttpCollection.Controllers
{
    using Model;
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FilterDemoController : ControllerBase
    {
        [HttpPost]
        public IActionResult TestValidateModel([FromBody] PersonValidateDemo person)
        {
            //throw new System.Exception("error");
            return Content("test");
        }
    }
}
