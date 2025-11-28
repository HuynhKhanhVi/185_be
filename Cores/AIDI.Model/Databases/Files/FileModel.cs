using AIDI.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Files
{
    [Table("Files")]
    public class FileModel
    {
        private static FileModel instance;

        public static FileModel Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FileModel();
                }

                return instance;
            }
        }

        [NotMapped]        
        public string NameOf_Topics => nameof(Topics).ToCamelCase();

        [NotMapped]
        public string NameOf_Name => nameof(Name).ToCamelCase();

        [NotMapped]
        public string NameOf_Time => nameof(Time).ToCamelCase();

        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public string StorageNumber { get; set; }

        public string InformationSympol { get; set; }

        public string EventName { get; set; }

        public string FieldID { get; set; }

        public string Author { get; set; }

        public string Topics { get; set; }

        public string Location { get; set; }

        public DateTime? Time { get; set; }

        public string Language { get; set; }

        public string UsageMode { get; set; }

        public string Quality { get; set; }

        public string PhysicalStatus { get; set; }

        public string Note { get; set; }

        public string HashTag { get; set; }

        public int? Type { get; set; }

        public bool? IsDeleted { get; set; }

        public string UserID { get; set;}

        public string FolderID { get; set; }

        public string OrganizationCode { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        public string DeletedBy { get; set; }

        public DateTime? RestoredDate { get; set; }

        public string RestoredBy { get; set; }

        [NotMapped]
        public string FullName { get; set; }

        [NotMapped]
        public string FieldName { get; set; }

        [NotMapped]
        public string FolderName { get; set; }

        [NotMapped]
        public string File { get; set; }

        public bool? IsOther { get; set; }

        public string Extension { get; set; }

        public DateTime? PinDated { get; set; }

        public string Color { get; set; }

        [NotMapped]
        public int? Size { get; set; }

        public DateTime? TrashDated { get; set; }

        public string TrashedBy { get; set; }

        public bool? IsTrashed { get; set; }

        public string Code { get; set; }

        public bool? IsAcceptEditShare { get; set; }

        [NotMapped]
        public string Path { get; set; }

        [NotMapped]
        public string LastModifiedUserFullName { get; set; }

        [NotMapped]
        public string LastModifiedUserAvatar { get; set; }
        
        public string RiskRecoveryStatus { get; set; }

        public bool? RiskRecovery { get; set; }

        [NotMapped]
        public string FileDownload { get; set; }

        public string? RefID { get; set; }

        public int? RefType { get; set; }
    }
}
