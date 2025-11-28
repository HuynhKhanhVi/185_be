using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Folders
{
    [Table("Folders")]
    public class FolderModel
    {
        private static FolderModel _instance;

        public static FolderModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new FolderModel();
                }

                return _instance;
            }
        }

        public static string NameOf_Name => nameof(Instance.Name).ToCamelCase();

        public static string NameOf_TimeShareFrom => nameof(Instance.TimeShareFrom).ToCamelCase();

        public static string NameOf_TimeShareTo => nameof(Instance.TimeShareTo).ToCamelCase();

        public static string NameOf_TypeRoleShare => nameof(Instance.TimeShareTo).ToCamelCase();

        public static string NameOf_PasswordHash => nameof(Instance.PasswordHash).ToCamelCase();

        [NotMapped]
        public int CountFolder { get; set; }

        [NotMapped]
        public int CountFile { get; set; }

        [NotMapped]
        public string FolderName { get; set; }

        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public bool? IsDeleted { get; set; }
        
        public string UserID { get; set; }

        public string ParentID { get; set; }

        public DateTime? PinDated { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? DeletedDate { get; set; }

        public string DeletedBy { get; set; }

        public string PasswordHash { get; set; }

        public bool? IsShare { get; set; }

        public int? ShareStatus { get; set; }

        public bool? IsLimitTimeShare { get; set; }

        public DateTime? TimeShareFrom { get; set; }

        public DateTime? TimeShareTo { get; set; }

        public int? TypeRoleShare { get; set; }

        public bool? IsAcceptWebsiteUseData { get; set; }

        public int? Type { get; set; }

        public int? Level { get; set; }

        [NotMapped]
        public bool? IsHasPassword { get; set; }

        public bool? IsTrashed { get; set; }

        public DateTime? TrashDated { get; set; }

        public string TrashedBy { get; set; }

        [NotMapped]
        public int? RemainDay { get; set; }

        [NotMapped]
        public int? TotalSize { get; set; }

        [NotMapped]
        public string UserFullName { get; set; }

        [NotMapped]
        public string UserAvatar { get; set; }

        [NotMapped]
        public string UserModifyFullName { get; set; }

        [NotMapped]
        public string UserModifyAvatar { get; set; }

        public string RiskRecoveryStatus { get; set; }

        public string Description { get; set; }

        public int? RefType { get; set; }

        public string? RefID { get; set; }
    }
}
