using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace AIDI.JS.Websites.Configs
{
    public class UpdateConfigPageJS
    {
        public List<ConfigPage> sections { get; set; }
    }

    public class UploadConfigJS
    {
        public List<IFormFile> Files { get; set; }
    }

    public class ConfigPage
    {
        public string SectionKey { get; set; }
        public string Content { get; set; }
        public bool IsVisible { get; set; }
    }
}
