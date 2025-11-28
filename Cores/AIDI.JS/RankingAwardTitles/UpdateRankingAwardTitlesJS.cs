using AIDI.Define;
using AIDI.JS.Filters;
using System.ComponentModel.DataAnnotations;

namespace AIDI.JS.RankingAwardTitles
{
    public class UpdateRankingAwardTitlesJS
    {
        [Required]
        public string ID { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.AwardTitles.NameEmpty)]
        public string Name { get; set; }

        public string Description { get; set; }

        public string Ribbon { get; set; }

        public string AvatarFrame { get; set; }
  
        public string Condition { get; set; }

        public string Note { get; set; }

        public int RankType { get; set; }

        public bool IsActive { get; set; }

        [Validator(isRequire: true, messageRequire: LanguageConstants.KeyFiles.Rate.AwardTitles.CodeEmpty)]
        public string Code { get; set; }

    }
}
