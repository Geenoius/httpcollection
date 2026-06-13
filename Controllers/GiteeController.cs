using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using System.Net.Http;
using System.Threading.Tasks;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GiteeController : ControllerBase
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<GiteeController> _logger;

        public GiteeController(IHttpClientFactory clientFactory,
            ILogger<GiteeController> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
        }

        [HttpGet]
        public async Task<string> GetReposAsync(int page, int per_page)
        {
            var client = _clientFactory.CreateClient();
            var rlt = await client.GetAsync($"https://gitee.com/api/v5/user/repos?page={page}&per_page={per_page}" +
                $"&sort=created&access_token=xx");
            return await rlt.Content.ReadAsStringAsync();
        }
    }
}
