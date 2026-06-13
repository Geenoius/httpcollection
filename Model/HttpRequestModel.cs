using System;

namespace HttpCollection.Model
{
    public class HttpRequestModel
    {
        public class WxPayResponse
        {
            public object PayInfo { get; set; }
            public string msg { get; set; }
            public bool isSuccess { get; set; }
        }
        public class Person
        {
            public int Age { get; set; }
            public string Name { get; set; }
        }
        public class Category
        {
            public int Id { get; set; }
            public int No { get; set; }
            public string Title { get; set; }
            public string NickName { get; set; }
            public DateTime CreateDate { get; set; }
        }
        public class TestMap
        {
            public string test { get; set; }
            public string testName { get; set; }
        }
        public class DemoOne
        {
            public string Sex { get; set; }
            public string NickName { get; set; }
        }
        public class DemoHeader
        {
            public string Host { get; set; }
            public string AcceptEncoding { get; set; }
        }
    }
}