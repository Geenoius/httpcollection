using System;

using Bogus;

using HttpCollection.Common;
using HttpCollection.Model;
using HttpCollection.Model.Config;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

using Newtonsoft.Json;
using AppSettings = HttpCollection.Common.AppSettings;

namespace HttpCollection.Controllers
{
    /// <summary>
    /// 使用getsection处理配置文件，直接映射实体操作
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ConfigurationController : ControllerBase
    {
        private readonly CommonConfig _commonConfig;
        private readonly IConfiguration _configuration;
        private readonly IOptions<MvcNewtonsoftJsonOptions> _optionsJson;

        public ConfigurationController(CommonConfig commonConfig
            ,IConfiguration configuration
            , IOptions<MvcNewtonsoftJsonOptions> optionsJson )
        {
            _commonConfig = commonConfig;
            _configuration = configuration;
            _optionsJson = optionsJson;
        }
        /// <summary>
        /// bind 单例模式，后续的文件修改，绑定的数据信息不会进行数据更新处理
        /// x,y,z变量的值，发布之后，进行更改配置文件，数据发生变化，但是k变量会重新读取最新数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult SayHi()
        {
            var faker = new Faker("zh_CN");

            for (int i = 0; i < 10; i++)
            {
                NLogUtil.WriteLokiLog(i%2==0?NLog.LogLevel.Info:NLog.LogLevel.Error
                 , LogType.Other
                 , $"MD{faker.Random.Number(20000,30000)}"
                 , $"{faker.Address.FullAddress()}");
            }

            var xk = new ForcastInfo
            {
              Point=12,
              Name="jack"
            };
            NLogUtil.WriteFileLog(NLog.LogLevel.Info, LogType.Other, "test", JsonConvert.SerializeObject(xk));
            var x = _commonConfig.BaseText;
            var y = _commonConfig.WechatConfig;
            var z = _commonConfig.Warehouses;
            var k = _configuration["CommonConfig:BaseText"];
            var zzz = AppSettings.appConfig("CommonConfig:BaseText");
            return Content($"hello from appsettings WechatConfig-{JsonConvert.SerializeObject(y)}," +
                $"z from warehouses-{JsonConvert.SerializeObject(z)}" +
                $"zzz from AppSettings.app.json-{zzz}" +
                $"k from cofiguration,not static,so return latest {k}");
        }
        /// <summary>
        /// 默认读取在应用启动后对 JSON 配置文件所做的更改。
        /// 应用运行期间，对于appseetings.json的更改会自动重载，前提加入配置读取的时候，允许了ReloadOnChanges:true
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string ReadFromAppsettingWhenRunning()
        {
            var cfg = new CommonConfig();
            _configuration.GetSection(CommonConfig.CommonConfigNode).Bind(cfg);
            //或者使用Get
            var cfg2 = _configuration.GetSection(CommonConfig.CommonConfigNode)
                .Get<CommonConfig>();
            return $"from appsettings {cfg.BaseText}";
        }

        /// <summary>
        /// 全局绑定对象之后，更改配置文件，进行读取内容测试,数据发生改变
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string ReadFromStaticAppsettingsGlobelBind()
        {
            return $"from appsettings {Model.AppSettings.GlobalBind}";
        }

        /// <summary>
        /// 全局绑定配置，但是不绑定到对象上边，更改配置文件，进行读取内容测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string ReadFromOptionalAppsettingsGlobelBind()
        {
            return $"from appsettings {Common.AppSettings.appConfig("GlobalBind")}";
        }

        [HttpGet]
        public string TestJsonDateTimeFormat()
        {
            var x = new Model.JsonDateTimeFormatDemo
            {
                NickName="jack",
                BirthDay = DateTime.Now
            };
            return JsonConvert.SerializeObject(x,_optionsJson.Value.SerializerSettings);
        }
        /// <summary>
        /// 如果不手动指定返回行为，那么默认就会走配置的satrtup里的json的格式化处理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public Model.JsonDateTimeFormatDemo TestJsonDateTimeFormat2()
        {
            var x = new Model.JsonDateTimeFormatDemo
            {
                NickName = "jack",
                BirthDay = DateTime.Now
            };
            return x;
        }
    }
}
