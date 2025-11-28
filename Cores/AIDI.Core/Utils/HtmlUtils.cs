using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public static class HtmlUtils
    {
        private static readonly Ganss.Xss.HtmlSanitizer htmlSanitizer;

        static HtmlUtils()
        {
            htmlSanitizer = new Ganss.Xss.HtmlSanitizer();

            // (Tuỳ chọn) Chỉ định thẻ được phép
            htmlSanitizer.AllowedTags.Add("iframe");
            htmlSanitizer.AllowedTags.Add("img");
            htmlSanitizer.AllowedTags.Add("a");
            htmlSanitizer.AllowedTags.Add("b");
            htmlSanitizer.AllowedTags.Add("s");
            htmlSanitizer.AllowedTags.Add("p");
            htmlSanitizer.AllowedTags.Add("span");
            htmlSanitizer.AllowedTags.Add("ul");
            htmlSanitizer.AllowedTags.Add("li");
            htmlSanitizer.AllowedTags.Add("div");
            htmlSanitizer.AllowedTags.Add("main");
            htmlSanitizer.AllowedTags.Add("section");

            htmlSanitizer.AllowedAttributes.Add("allowfullscreen");
            htmlSanitizer.AllowedAttributes.Add("src"); // cho phép ảnh base64
            htmlSanitizer.AllowedAttributes.Add("alt");
            htmlSanitizer.AllowedAttributes.Add("width");
            htmlSanitizer.AllowedAttributes.Add("height");
            htmlSanitizer.AllowedAttributes.Add("classname");
            htmlSanitizer.AllowedAttributes.Add("style");
            htmlSanitizer.AllowedAttributes.Add("title");

            htmlSanitizer.AllowedSchemes.Add("https");
            htmlSanitizer.AllowedSchemes.Add("data");
        }

        public static string Sanitize(string? html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            return htmlSanitizer.Sanitize(html);
        }
    }
}
