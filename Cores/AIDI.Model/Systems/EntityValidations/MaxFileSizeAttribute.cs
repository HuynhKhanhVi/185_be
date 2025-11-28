using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace AIDI.Model.Systems.EntityValidations
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;
        private readonly int _maxItem;
        public MaxFileSizeAttribute(int maxFileSize, int maxItem = 10)
        {
            _maxFileSize = maxFileSize;
            _maxItem = maxItem;
        }

        protected override ValidationResult IsValid(
        object value, ValidationContext validationContext)
        {
            var files = value as IEnumerable<IFormFile>;
            if (files != null)
            {
                var fileTotal = files.Count();
                if (fileTotal > _maxItem)
                {
                    return new ValidationResult(GetErrorMessageMaxItem);
                }
                foreach (var file in files.ToList())
                {
                    if (file.Length > _maxFileSize)
                    {
                        return new ValidationResult(GetErrorMessageMaxSise(file.FileName));
                    }
                }
            }

            return ValidationResult.Success;
        }

        private string GetErrorMessageMaxSise(string fileName) => $"Kích thước file {fileName} vượt tối đa cho phép là {Math.Round(Convert.ToDecimal(_maxFileSize / 1024 / 1024), 2)} Mb";

        private string GetErrorMessageMaxItem => $"Số file được phép tối đa là {_maxItem} file";
    }
}
