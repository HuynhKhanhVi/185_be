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
    public class NumberTargetAttribute : ValidationAttribute
    {
        public readonly double[] args;
        public NumberTargetAttribute(double[] args)
        {
            this.args = args;
        }
        public NumberTargetAttribute(double args)
        {
            this.args = new double[] { args };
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
            double newVal = 0;
            if (value == null)
            {
                return true;
            }
            double.TryParse(value?.ToString() ?? "", out newVal);

            result = args.Contains(newVal);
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
