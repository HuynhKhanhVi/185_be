using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace AIDI.JS.Websites.News
{
    public class UploadFileNewJS
    {
        public IFormFile File { get; set; }

        public string TempId { get; set; }
    }

    public class FileNewJS
    {
        public List<UploadFileNewJS> fileNews { get; set; }
    }
}
