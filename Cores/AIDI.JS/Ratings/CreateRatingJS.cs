using AIDI.Define;
using AIDI.JS.Filters;
using System;
using System.Collections.Generic;

namespace AIDI.JS.Ratings
{
    public class CreateRatingJS
    {
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.NameEmpty)]
        public string Title { get; set; }
        public string Description { get; set; }
        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.PrimaryEmpty)]
        public bool Primary { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.FromTimeEmpty)]
        public DateTime FromTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.ToTimeEmpty)]
        public DateTime ToTime { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.AwardEmptyPersonal)]
        public List<string> AwardPersonalIds { get; set; }

        public List<AwardCriteriaPersonal> AwardPersonalCriterias { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.AwardEmptyDepartment)]
        public List<string> AwardDepartmentIds { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.CodeEmpty)]
        public string Code { get; set; }

        public List<AwardCriteriaDepartment> AwardDepartmentCrietiras { get; set; }

        // Loại trừ users
        public List<string> userExcludes { get; set; }
    }

    public class AwardCriteriaPersonal
    {
        public string AwardId { get; set; }
        public string CriteriaId { get; set; }
        public string Operator { get; set; }
        public decimal TargetValue { get; set; }
    }

    public class AwardCriteriaDepartment
    {
        public string AwardId { get; set; }
        public string AwardPersonalId { get; set; }
        public string Operator { get; set; }
        public decimal TargetValue { get; set; }
    }
}
