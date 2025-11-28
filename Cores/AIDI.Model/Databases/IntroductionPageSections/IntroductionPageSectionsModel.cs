using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.IntroductionPageSections
{
    [Table("IntroductionPageSections")]
    public class IntroductionPageSectionsModel
    {
        [Key]
        public string ID { get; set; }
        public string SectionKey { get; set; }
        public string Content { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsVisible { get; set; }
        public int OrderIndex { get; set; }
    }
}
