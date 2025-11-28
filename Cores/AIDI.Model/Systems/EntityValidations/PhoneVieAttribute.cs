using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace AIDI.Model.Systems.EntityValidations
{
    [AttributeUsage(AttributeTargets.Property
          | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = true)]
    public class PhoneVieAttribute : ValidationAttribute
    {
        string[] areaCode = new string[] { "032", "033", "034", "035", "036", "037",
            "038", "039", "070", "079", "077","076","078", "083", "084","085","081","082","056","058","059" };

        string[] areaCodeTel = new string[] { "296", "254", "209", "204", "291", "222", "275", "256", "274",
        "271", "252", "290","292","206","236","262", "261", "215", "251", "277","269", "226","24", "239",
            "220", "225", "293", "28", "221", "258", "297", "260", "213", "263", "205", "214", "272",
        "228", "238", "259", "229", "257", "232", "235", "255", "203","233", "299", "212", "276", "227",
        "208", "237", "234", "273", "294", "207", "270", "216"};

        private bool haveTel;
        public PhoneVieAttribute(bool haveTel = false)
        {
            this.haveTel = haveTel;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            var errorMsg = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
            MergeAttribute(context.Attributes, "data-val-inforeference", errorMsg);
        }

        public override bool IsValid(object value)
        {
            bool result = false;
            string input = value?.ToString() ?? "";
            if (input.Length == 0)
            {
                return true;
            }

            result = areaCode.Any(x => input.StartsWith(x));
            if (haveTel && !result)
            {
                result = areaCode.Any(x => input.StartsWith(x));
            }
            return result;
        }

        private bool MergeAttribute(
              IDictionary<string, string> attributes,
              string key,
              string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false;
            }
            attributes.Add(key, value);
            return true;
        }
    }
}
