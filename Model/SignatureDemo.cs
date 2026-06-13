using System.Collections.Generic;

namespace HttpCollection.Model
{
    public class SignatureDemo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string TimeStamp { get; set; }
        public List<Detail> Details { get; set; }

        public class Detail
        {
            public string De1 { get; set; }
            public string Ae1 { get; set; }
            public string aAe1 { get; set; }
        }
    }
}
