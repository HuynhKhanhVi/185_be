using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Filters
{
    public class ValidatorAttribute : ValidationAttribute
    {
        private bool _isRequire = false;
        private string _messageRequire = "";
        private bool _isExist = false;
        private string _messageExist = "";
        private object[] _exists = null;

        public ValidatorAttribute(bool isRequire = false, string messageRequire = "", bool isExist = false, string messageExist = "", object[] exists = null)
        {
            _isRequire = isRequire; 
            _messageRequire = messageRequire;
            _isExist = isExist;
            _messageExist = messageExist;
            _exists = exists;
        }

        public Tuple<bool, string> Validate(object value)
        {
            if (_isRequire && value == null)
            {
                return new Tuple<bool, string>(false, "");
            }

            Type valueType = value?.GetType();

            if (valueType == typeof(string))
            {
                return HandleValidateString((string)value);
            }
            if (valueType == typeof(int))
            {
                return HandleValidateInt((int?)value);
            }
            else if (valueType != null && valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(List<>))
            {
                return HandleValidateList(value);
            }
            else if (valueType != null && valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(IList<>))
            {
                return HandleValidateList(value);
            }
            else if (valueType != null && valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            {
                return HandleValidateList(value);
            }
            else if (valueType == typeof(IFormFile))
            {
                return HandleValidateIFormFile((IFormFile?)value);
            }
            else if (valueType == typeof(DateTime))
            {
                return HandleValidateDateTime((DateTime?)value);
            }

            return new Tuple<bool, string>(true, "");
        }

        public Tuple<bool, string> HandleValidateString(string value)
        {
            if (_isRequire && string.IsNullOrEmpty(value))
            {
                return new Tuple<bool, string>(false, _messageRequire);
            }

            if (_isExist && _exists != null && _exists.Length > 0)
            {
                if (_exists.FirstOrDefault(p => p.ToString() == value) == null)
                {
                    return new Tuple<bool, string>(false, _messageExist);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        public Tuple<bool, string> HandleValidateInt(int? value)
        {
            if (_isRequire && value == null)
            {
                return new Tuple<bool, string>(false, _messageRequire);
            }

            if (_isExist && _exists != null && _exists.Length > 0)
            {
                if (_exists.FirstOrDefault(p => Convert.ToInt32(p) == value) == null)
                {
                    return new Tuple<bool, string>(false, _messageExist);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        public Tuple<bool, string> HandleValidateList(object value)
        {
            if (_isRequire)
            {
                if (value == null)
                {
                    return new Tuple<bool, string>(false, _messageRequire);
                }

                if (!(value is IEnumerable<object> enumerable && enumerable.Cast<object>().Any()))
                {
                    return new Tuple<bool, string>(false, _messageRequire);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        public Tuple<bool, string> HandleValidateIFormFile(IFormFile? value)
        {
            if (_isRequire)
            {
                if (value == null)
                {
                    return new Tuple<bool, string>(false, _messageRequire);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        public Tuple<bool, string> HandleValidateDateTime(DateTime? value)
        {
            if (_isRequire)
            {
                if (value == null)
                {
                    return new Tuple<bool, string>(false, _messageRequire);
                }
            }

            return new Tuple<bool, string>(true, "");
        }

        public override bool IsValid(object value)
        {
            return true;
        }
    }
}
