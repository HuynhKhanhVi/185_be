using System.Collections.Generic;

namespace AIDI.JS.Websites.IntroductionPages
{
    public class IntroPage
    {
        public string SectionKey { get; set; }
        public string Content { get; set; }
        public bool IsVisible { get; set; }
    }

    public class UpdateIntroPageJS
    {
        public List<IntroPage> sections { get; set; }
    }
}
