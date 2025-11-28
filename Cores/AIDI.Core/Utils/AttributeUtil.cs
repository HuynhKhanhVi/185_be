using AIDI.JS.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class AttributeUtil
    {
        public static List<Tuple<PropertyInfo, ValidatorAttribute>> GetPropertiesWithValidatorAttributes(object model)
        {
            List<Tuple<PropertyInfo, ValidatorAttribute>> propertiesWithValidators = new List<Tuple<PropertyInfo, ValidatorAttribute>>();

            PropertyInfo[] properties = model.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                object[] validationAttributes = property.GetCustomAttributes(typeof(ValidatorAttribute), false);

                if (validationAttributes.Length == 1)
                {
                    propertiesWithValidators.Add(new Tuple<PropertyInfo, ValidatorAttribute>(property, (ValidatorAttribute)validationAttributes[0]));
                }
            }

            return propertiesWithValidators;
        }

        public static object GetPropertyValue(object model, PropertyInfo propertyInfo)
        {
            object value = propertyInfo.GetValue(model, null);

            return value;
        }
    }
}
