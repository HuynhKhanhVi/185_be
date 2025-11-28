using AIDI.JS.Filters;

namespace AIDI.JS.Ratings
{
    public class UpdateRatingJS : CreateRatingJS
    {
        [Validator(isRequire: true)]
        public string ID { get; set; }
    }

    public class TurnAvatarJS 
    {
        public string ratingId { get; set; }
        public string awardTitleId { get; set; }
        public string targetType { get; set; }
        public bool isFrameVisible { get; set; }
    }
}
