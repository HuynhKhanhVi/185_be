using AIDI.JS.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using AIDI.Model.Databases.NewsFile;
namespace AIDI.JS.Websites.News
{
    public class CreateWebPagesJS
    {
        public string TitlePage { get; set; }
    }

    public class CreateNewsJS
    {
        public string Title { get; set; }
        public string WebsitePageId { get; set; }
        public DateTime? PublicationTime { get; set; }
        public string Location { get; set; }
        public string Content { get; set; }
        public int Status { get; set; }
        public List<IFormFile> Files { get; set; }
        public List<NewsFileModel>? FilesShare { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }

    }
}
