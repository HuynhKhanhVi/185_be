using AIDI.Define;
using AIDI.JS.Filters;

namespace AIDI.JS.Websites.Contacts
{
    public class ChangeStatusSuccessJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Websites.Contact.IDEmpty)]
        public string ID { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Websites.Contact.SolutionEmpty)]
        public string Solution { get; set; }
    }

    public class ChangeStatusSpamJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Websites.Contact.IDEmpty)]
        public string ID { get; set; }
    }
}
