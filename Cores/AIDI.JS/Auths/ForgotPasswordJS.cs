using System.ComponentModel.DataAnnotations;
namespace AIDI.JS.Auths
{
    public class ForgotPasswordJS
    {
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }
    }
}
