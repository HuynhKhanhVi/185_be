using AIDI.Helpers;
using AIDI.Model.Databases.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Staffs
{
    [Table("Staffs")]
    public class StaffModel
    {
        private static StaffModel _instance;

        public static StaffModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaffModel();
                }

                return _instance;
            }
        }

        public static string NameOf_FirstName => nameof(Instance.FirstName).ToCamelCase();

        public static string NameOf_LastName => nameof(Instance.LastName).ToCamelCase();

        public static string NameOf_PhoneNumber => nameof(Instance.PhoneNumber).ToCamelCase();

        public static string NameOf_Email => nameof(Instance.Email).ToCamelCase();

        public static string NameOf_ProvinceID => nameof(Instance.ProvinceID).ToCamelCase();

        public static string NameOf_DistrictID => nameof(Instance.DistrictID).ToCamelCase();

        public static string NameOf_WardID => nameof(Instance.WardID).ToCamelCase();

        public static string NameOf_Address => nameof(Instance.Address).ToCamelCase();

        public static string NameOf_Position => "Positions";

        [Key]
        [Required]
        public string ID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Avatar { get; set; }

        public string ProvinceID { get; set; }

        public string DistrictID { get; set; }

        public string WardID { get; set; }

        public string Address { get; set; }

        public string UserID { get; set; }

        public string Sign { get; set; }

        public string Stamp { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        [NotMapped]
        public string FullName { get; set; }

        public string SignEncrypted { get; set; }
        public string StampEncrypted { get; set; }
        public string EmailPersonal { get; set; }
    }
}
