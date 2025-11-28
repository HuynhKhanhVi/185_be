using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Utils;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Filters;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AIDI.Core.Filters
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //if (!context.ModelState.IsValid)
            //{
            //    context.Result = new BadRequestObjectResult(context.ModelState);
            //}

            ResultJs resultJs = new ResultJs();

            string headerLanguage = LanguageService.GetHeaderLanguage(context.HttpContext.Request);

            object model = context.ActionArguments.Values.FirstOrDefault();

            if (model == null)
            {
                context.Result = ResponseServerExtension.Failure((Controller)context.Controller, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage), data: resultJs);

                return;
            }

            List<Tuple<PropertyInfo, ValidatorAttribute>> properties = AttributeUtil.GetPropertiesWithValidatorAttributes(model);

            Tuple<PropertyInfo, ValidatorAttribute> property = null;

            Tuple<bool, string> validateProperty = null;

            Dictionary<string, string> errors = new Dictionary<string, string>();

            for (int i = 0; i < properties.Count; i++)
            {
                property = properties[i];

                validateProperty = property.Item2.Validate(AttributeUtil.GetPropertyValue(model, property.Item1));

                if (!validateProperty.Item1)
                {
                    errors.Add(property.Item1.Name.ToCamelCase(), LanguageService.TranslateFile(validateProperty.Item2, headerLanguage));
                }
            }

            if (errors.Count > 0)
            {
                context.Result = ResponseServerExtension.Failure2((Controller)context.Controller, message: null, errors: errors);

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}