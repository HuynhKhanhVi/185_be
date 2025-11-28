using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Tasks
{
    public class CreateTaskResult
    {
        public string ID { get; set; } = null!;
        public string? TaskID { get; set; } = null!;
        public string? TaskWorkID { get; set; } = null;
        public string? Content { get; set; } = null;
        public List<IFormFile> Files { get; set; }
        public string CreatedBy { get; set; } = null!;
        public bool IsLate { get; set; } = false;
        public string TaskUserID { get; set; } = null!;
    }
}
