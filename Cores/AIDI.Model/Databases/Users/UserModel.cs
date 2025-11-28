using AIDI.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Users
{
    [Table("Users")]
    public class UserModel
    {
        private static UserModel _instance;

        public static UserModel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new UserModel();
                }

                return _instance;
            }
        }

        public static string NameOf_UserName => nameof(Instance.UserName).ToCamelCase();

        public static string NameOf_PasswordHash => nameof(Instance.PasswordHash).ToCamelCase();

        [Key]
        [Required]
        public string ID { get; set; }

        public string CustomerID { get; set; }

        public int? NationID { get; set; }

        public string FullName { get; set; }

        public string UserName { get; set; }

        public string PasswordHash { get; set; }

        public bool? IsCustomer { get; set; }

        public bool? IsOnline { get; set; }

        public DateTime? LastLogin { get; set; }

        public int? Status { get; set; }

        public bool? TwoFactorEnabled { get; set; }

        public int? AccessFailedCount { get; set; }

        public bool? PhoneNumberConfirmed { get; set; }

        public string ConcurrencyStamp { get; set; }

        public bool? EmailConfirmed { get; set; }

        public bool? LockoutEnabled { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string StripeCustomerID { get; set; }

        public string VerifyiedCode { get; set; }

        public DateTime? VerifyiedDate { get; set; }

        public string ReasonLock { get; set; }

        public string LockedBy { get; set; }

        public DateTime? LockedDate { get; set; }

        public DateTime? BannedFrom { get; set; }

        public DateTime? BannedTo { get; set; }

        public string CreatedBy { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public DateTime? DateTimeOffset { get; set; }

        public DateTime? LockoutEnd { get; set; }

        public string NormalizedEmail { get; set; }

        public string SecurityStamp { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string ReasonLockEN { get; set; }

        public string RoleID { get; set; }

        public string NormalizedUserName { get; set; }

        public DateTime? BlockFromDate { get; set; }

        public DateTime? BlockToDate { get; set; }
        public string DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string RoleName { get; set; }

        [NotMapped]
        public string Avatar { get; set; }

        [NotMapped]
        public string Departments { get; set; }

        [NotMapped]
        public string Roles { get; set; }
    }
}
