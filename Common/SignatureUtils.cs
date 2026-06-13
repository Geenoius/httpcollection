namespace HttpCollection.Common
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json;

    namespace ApiSignatureDemo.Utils
    {
        using Microsoft.AspNetCore.DataProtection.KeyManagement;
        using Newtonsoft.Json;
        using Newtonsoft.Json.Linq;
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Security.Cryptography;
        using System.Text;

        namespace ApiSignatureDemo.Utils
        {
            /// <summary>
            /// API签名工具类（基于Newtonsoft.Json实现，遵循对外接口签名规范）
            /// </summary>
            public static class SignatureUtils
            {
                /// <summary>
                /// 生成签名
                /// </summary>
                /// <param name="appId">应用ID</param>
                /// <param name="timestamp">时间戳（秒级）</param>
                /// <param name="requestBody">JSON格式的请求体</param>
                /// <param name="appKey">应用密钥</param>
                /// <returns>大写的MD5签名字符串</returns>
                public static string GenerateSign(string appId, string timestamp, string requestBody, string appKey)
                {
                    // 1. 扁平化并排序请求参数（基于Newtonsoft.Json）
                    var flatParams = FlattenAndSortParams(requestBody);

                    // 2. 拼接签名字符串：AppId + Timestamp + 排序扁平化参数字符串 + AppKey {appKey}
                    var signSource = $"{appId}{timestamp}{flatParams}";

                    // 3. HMAC-SHA256进行加签处理
                    // 关键点：统一UTF-8编码
                    byte[] keyBytes = Encoding.UTF8.GetBytes(appKey);
                    byte[] plainBytes = Encoding.UTF8.GetBytes(signSource);
                    var sign = string.Empty;
                    using (var hmac = new HMACSHA256(keyBytes))
                    {
                        byte[] hashBytes = hmac.ComputeHash(plainBytes);
                        // 关键点：转大写，移除分隔符
                        sign = BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();
                    }

                    return sign;
                }

                /// <summary>
                /// 验证签名是否有效
                /// </summary>
                /// <param name="appId">请求头中的AppId</param>
                /// <param name="timestamp">请求头中的Timestamp</param>
                /// <param name="sign">请求头中的Sign</param>
                /// <param name="requestBody">请求体</param>
                /// <param name="appKey">从配置获取的AppKey</param>
                /// <param name="timeTolerance">时间容忍度（秒），默认180秒</param>
                /// <returns>验证结果</returns>
                public static (bool IsValid, string ErrorMsg) ValidateSign(
                    string appId,
                    string timestamp,
                    string sign,
                    string requestBody,
                    string appKey,
                    int timeTolerance = 180)
                {
                    // 1. 校验参数完整性
                    if (string.IsNullOrEmpty(appId))
                        return (false, "请求头缺少AppId参数");

                    if (string.IsNullOrEmpty(timestamp))
                        return (false, "请求头缺少Timestamp参数");

                    if (string.IsNullOrEmpty(sign))
                        return (false, "请求头缺少Sign参数");

                    // 2. 校验时间戳有效性
                    if (!long.TryParse(timestamp, out var timestampLong))
                        return (false, "Timestamp格式错误，必须为秒级Unix时间戳");

                    var serverTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    var timeDiff = Math.Abs(serverTime - timestampLong);
                    if (timeDiff > timeTolerance)
                        return (false, $"请求已过期，时间戳与服务器时间相差超过{timeTolerance}秒");

                    // 3. 重新计算签名
                    var calculatedSign = GenerateSign(appId, timestamp, requestBody, appKey);

                    // 4. 比对签名（注意：此处使用常量时间比较，防止时序攻击）
                    var isValid = CryptographicOperations.FixedTimeEquals(
                        Encoding.UTF8.GetBytes(calculatedSign),
                        Encoding.UTF8.GetBytes(sign));

                    return isValid
                        ? (true, string.Empty)
                        : (false, "签名验证失败");
                }

                /// <summary>
                /// 将JSON参数扁平化并排序（基于Newtonsoft.Json实现核心规则）
                /// </summary>
                /// <param name="jsonString">JSON格式的请求体</param>
                /// <returns>扁平化排序后的参数字符串（key1=value1&key2=value2...）</returns>
                private static string FlattenAndSortParams(string jsonString)
                {
                    if (string.IsNullOrEmpty(jsonString))
                        return string.Empty;

                    // 使用Newtonsoft.Json解析JSON
                    var jToken = JToken.Parse(jsonString);
                    var flatParams = new SortedDictionary<string, string>(StringComparer.Ordinal);

                    // 递归扁平化参数
                    FlattenJToken(jToken, "", flatParams);

                    // 拼接为key=value&key=value格式
                    return string.Join("&", flatParams.Select(kvp => $"{kvp.Key}={kvp.Value}"));
                }

                /// <summary>
                /// 递归扁平化JToken（Newtonsoft.Json核心处理逻辑）
                /// </summary>
                /// <param name="jToken">JSON元素</param>
                /// <param name="prefix">前缀（用于拼接层级）</param>
                /// <param name="flatParams">存储扁平化参数的有序字典</param>
                private static void FlattenJToken(JToken jToken, string prefix, SortedDictionary<string, string> flatParams)
                {
                    switch (jToken.Type)
                    {
                        case JTokenType.Object:
                            // 对象：按键名Ordinal升序排序后递归处理
                            var jObject = (JObject)jToken;
                            var properties = jObject.Properties().OrderBy(p => p.Name, StringComparer.Ordinal);
                            foreach (var prop in properties)
                            {
                                var newPrefix = string.IsNullOrEmpty(prefix) ? prop.Name : $"{prefix}.{prop.Name}";
                                FlattenJToken(prop.Value, newPrefix, flatParams);
                            }
                            break;

                        case JTokenType.Array:
                            // 数组：保持原有顺序，使用[index]标识
                            var jArray = (JArray)jToken;
                            var index = 0;
                            foreach (var arrayItem in jArray)
                            {
                                var newPrefix = $"{prefix}[{index}]";
                                FlattenJToken(arrayItem, newPrefix, flatParams);
                                index++;
                            }
                            break;

                        default:
                            // 基础类型：直接添加到字典（处理null/空值）
                            string value;
                            if (jToken.Type == JTokenType.Null)
                            {
                                value = "null";
                            }
                            else if (jToken.Type == JTokenType.String)
                            {
                                // 保留空字符串
                                value = jToken.Value<string>() ?? "";
                            }
                            else
                            {
                                // 数字/布尔等类型直接转字符串
                                value = jToken.ToString();
                            }

                            flatParams[prefix] = value;
                            break;
                    }
                }
            }
        }
    }
}
