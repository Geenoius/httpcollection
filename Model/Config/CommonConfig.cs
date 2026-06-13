using System.Collections.Generic;

namespace HttpCollection.Model.Config
{
    public class CommonConfig
    {
        public const string CommonConfigNode = "CommonConfig";
        public string BaseText { get; set; }
        public WechatInfo WechatConfig { get; set; }
        public List<Warehouse> Warehouses { get; set; }

        public class WechatInfo
        {
            public string Title { get; set; }
            public string Description { get; set; }
        }
        public class Warehouse
        {
            public string Name { get; set; }
            public string Description { get; set; }
        }

    }
}
