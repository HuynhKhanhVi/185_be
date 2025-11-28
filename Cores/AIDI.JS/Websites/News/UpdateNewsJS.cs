using AIDI.Model.Databases.NewsFile;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Websites.News
{
    public class UpdateNewsJS
    {
        public string ID { get; set; }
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
        public string ListDeletedFile { get; set; }
        public string ListDeletedFileShare { get; set; }
        public bool IsChange { get; set; }

    }
}
