using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace HttpCollection.Common
{
    /// <summary>
    /// 这个就是参考了Nop的注入方式，实际也是当前HttpClientFactory允许的方式
    /// </summary>
    public class DemoHttpClient
    {
        private readonly HttpClient _httpClient;

        public DemoHttpClient(HttpClient httpClient)
        {
            //httpClient.BaseAddress = new Uri("");
             _httpClient = httpClient;
        }
        
        public async Task<string> GetAsync(string url)
        {
            var response = await _httpClient.GetAsync(url);
            
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> PostFromUrlEncodeAsync(string url)
        {
            FormUrlEncodedContent content = new FormUrlEncodedContent(new SortedDictionary<string,string>()
            {
                {"name","jack"},
                {"age","12"}
            });
            var response = await _httpClient.PostAsync(url,content);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> PostJsonAsync(string url)
        {
            var tmpObj = new { name="jack",sex="mail" };
            var content = new StringContent(JsonConvert.SerializeObject(tmpObj), System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url,content);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> PostJsonWithHeaderAsync(string url)
        {
            var tmpObj = new { name="jack",sex="mail" };
            //添加自定义Header
            _httpClient.DefaultRequestHeaders.Add("KToken", "123456");
            var content = new StringContent(JsonConvert.SerializeObject(tmpObj), System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url,content);
            return await response.Content.ReadAsStringAsync();
        }
    }
}