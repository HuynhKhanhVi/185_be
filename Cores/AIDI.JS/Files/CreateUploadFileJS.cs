using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Files
{
    public class CreateUploadFileJS
    {
        public IFormFile File { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.FolderIDEmpty)]
        public string FolderID { get; set; }
    }
}
