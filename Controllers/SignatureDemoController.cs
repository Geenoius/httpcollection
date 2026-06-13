using HttpCollection.Attributes;
using HttpCollection.Common.ApiSignatureDemo.Utils.ApiSignatureDemo.Utils;
using HttpCollection.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;

namespace HttpCollection.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SignatureDemoController : ControllerBase
    {
        [HttpPost]
        [RequireSignature]
        public void TestSignature(ApiResponse rps)
        {
            var x = rps;
            Console.WriteLine(rps);
        }
        [HttpPost]
        public string GenSignature(SignatureDemo demo)
        {
            var tmpJson = JsonConvert.SerializeObject(demo);
            var tmpSign = SignatureUtils.GenerateSign("TEST_APP_001", demo.TimeStamp, tmpJson, "test_secret_key_123456");
            Console.WriteLine(tmpSign);
            return tmpSign;
        }
        [HttpPost]
        public string ValidateSignature(SignatureDemo demo)
        {
            var tmpJson = JsonConvert.SerializeObject(demo);
            var tmpSign = SignatureUtils.ValidateSign("TEST_APP_001", demo.TimeStamp, "2760E106C3A72DB6E779B63B8D4FFE56", tmpJson, "test_secret_key_123456",3600);
            Console.WriteLine(tmpSign);
            return "ok";
        }
    }
}
