using System.ComponentModel.DataAnnotations;

namespace AIDI.Model.Config
{
    public class ServerResult
    {
        public string Data { get; set; }
        public string Message { get; set; }
        public string exception { get; set; }
        public int StatusCode { get; set; }
    }

    public class UserModelCreate
    {
        public string Id { get; set; }
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 5)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        //public IEnumerable<RoleModel> RoleList { get; set; }
    }
}
