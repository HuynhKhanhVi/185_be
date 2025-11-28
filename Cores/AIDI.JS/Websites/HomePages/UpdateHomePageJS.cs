
using System.Collections.Generic;

namespace AIDI.JS.Websites.HomePages
{
    public class UpdateHomePageJS
    {
        public List<HomePage> sections { get; set; }
    }

    public class HomePage
    {
        public string SectionKey { get; set; }
        public string Content { get; set; }
        public bool IsVisible { get; set; }
    }
}
