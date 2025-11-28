using AIDI.Define;
using AIDI.JS.Filters;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace AIDI.JS.Emails
{
    public class UpdateSignatureJS
    {

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Global.DataInvalid)]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.NameEmpty)]
        public string UserEmail { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.Contentmpty)]
        public string SignatureName { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.Contentmpty)]
        public string SignatureContent { get; set; }

        public bool IsDefault { get; set; } = false;

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.FromTimeEmpty)]
        public DateTime CreatedAt { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Task.ToTimeEmpty)]
        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        public bool IsReplyAndForward { get; set; } = false;

        public List<IFormFile> Files { get; set; }
    }
}
