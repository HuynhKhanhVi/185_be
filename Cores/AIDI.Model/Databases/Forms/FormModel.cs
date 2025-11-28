using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Forms
{
    [Table("Form")]
    public class FormModel
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int Personnal { get; set; }
        public int Status { get; set; }
        public string Form { get; set; }
        public int Type { get; set; }
        public bool IsDeleted { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsPin { get; set; }
        public DateTime? PinDate { get; set; }
    }
}
