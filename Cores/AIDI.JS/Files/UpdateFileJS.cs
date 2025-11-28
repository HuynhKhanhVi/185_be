using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Files
{
    public class UpdateFileJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.NameEmpty)]
        public string Name { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.OrganizationCodeEmpty)]
        public string OrganizationCode { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.StorageNumberEmpty)]
        public string StorageNumber { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.InformationSympolEmpty)]
        public string InformationSympol { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.EventNameEmpty)]
        public string EventName { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.TopicEmpty)]
        public List<string> Topics { get; set; }

        public string FieldID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.AuthorEmpty)]
        public string Author { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.LocationEmpty)]
        public string Location { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.TimeEmpty)]
        public DateTime? Time { get; set; }

        // [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.LanguageEmpty)]
        public string Language { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.PhysicalStatusEmpty)]
        public string PhysicalStatus { get; set; }

        // [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.QualityEmpty)]
        public string Quality { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.UsageModeEmpty)]
        public string UsageMode { get; set; }

        public string Note { get; set; }

        public string HashTag { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.FolderIDEmpty)]
        public string FolderID { get; set; }

        public string Color { get; set; }

        //[Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.FileEmpty)]
        public List<IFormFile> Files { get; set; }

        public List<string> FileDataDeleteIds { get; set; }

        public bool? IsAcceptEditShare { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.File.RiskRecoveryStatusEmpty)]
        public string RiskRecoveryStatus { get; set; }

        public bool? RiskRecovery { get; set; }
    } 
}
