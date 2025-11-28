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
    public class CreateInternalDocumentsJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.NameEmpty)]
        //public string DepartmentsID { get; set; }
        //[Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.Contentmpty)]
        public string FileName { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.Contentmpty)]
        public string DocumentId { get; set; }
        public string DocumentNumber { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.FromTimeEmpty)]
        public string Classification { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.ToTimeEmpty)]
        public string UrgencyLevel { get; set; }
        public string RelatedDocuments { get; set; }
        public string ReplacedDocuments { get; set; }
        public string Description { get; set; }
        public int Status { get; set; } = 1; // Default status is 1 (active)
        public string Departments { get; set; }
        public List<IFormFile> Files { get; set; }
    }
}
