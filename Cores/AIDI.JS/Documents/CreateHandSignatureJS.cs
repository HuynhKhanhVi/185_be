using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Documents
{
    public class CreateHandSignatureJS
    {
        public string ID { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.NameEmpty)]
        public string StaffID { get; set; }
        public string Meta { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
