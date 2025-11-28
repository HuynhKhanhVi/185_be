using System.ComponentModel.DataAnnotations;

namespace AIDI.Model.Databases.StorageFrame
{
    public class StorageFrameModel
    {
        [Key]
        public string ID { get; set; }
        public int TypeAward { get; set; }
        public string PathAvatarFrame { get; set; }
        public string PathRibbon { get; set; }
        public string TypeFrame { get; set; }
    }
}