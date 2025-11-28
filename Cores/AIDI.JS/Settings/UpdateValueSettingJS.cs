using AIDI.JS.Filters;

namespace AIDI.JS.Settings
{
    public class UpdateValueSettingJS
    {
        [Validator(isRequire: true)]
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
    }
}
