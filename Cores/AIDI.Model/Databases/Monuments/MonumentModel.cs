using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Monuments
{
    [Table("Monuments")]
    public class MonumentModel
    {
        [Key]
        [Required]
        [Column("ID")]
        public string ID { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("RecognitionDecision")]
        public string RecognitionDecision { get; set; }

        [Column("Address")]
        public string Address { get; set; }

        [Column("Description")]
        public string Description { get; set; }

        [Column("MonumentDescriptionInformation")]
        public string MonumentDescriptionInformation { get; set; }

        [Column("YearOfConstruction")]
        public string YearOfConstruction { get; set; }

        [Column("Rating")]
        public string Rating { get; set; }

        [Column("Location")]
        public string Location { get; set; }

        [Column("TypeOfMonument")]
        public int? TypeOfMonument { get; set; }

        [Column("PriorityMode")]
        public int? PriorityMode { get; set; }

        [Column("Summary")]
        public string Summary { get; set; }

        [Column("Architecture")]
        public string Architecture { get; set; }

        [Column("IsPublic")]
        public bool? IsPublic { get; set; }

        [Column("IsDeleted")]
        public bool? IsDeleted { get; set; }

        [Column("DeletedDate")]
        public DateTime? DeletedDate { get; set; }

        [Column("DeletedBy")]
        public string DeletedBy { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Column("CreatedBy")]
        public string CreatedBy { get; set; }

        [Column("ModifiedDate")]
        public DateTime? ModifiedDate { get; set; }

        [Column("ModifiedBy")]
        public string ModifiedBy { get; set; }

        [Column("UserID")]
        public string UserID { get; set; }

        [Column("Status")]
        public int? Status { get; set; }

        [NotMapped]
        public string Avatar { get; set; }

        [NotMapped]
        public bool? IsEdit { get; set; }

        [NotMapped]
        public bool? IsView { get; set; }

        public int? Type { get; set; }
    }
}
