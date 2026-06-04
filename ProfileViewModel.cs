using System.ComponentModel.DataAnnotations;
namespace SomaAfrika.Models
{
    public class ProfileViewModel
    {
        [Required] public string FullName { get; set; } = "";
        [Required] public string Campus { get; set; } = "";
        public string Email { get; set; } = "";
        public int TrustScore { get; set; }
    }
    public class ChangePasswordViewModel
    {
        [Required][Display(Name = "Current Password")][DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = "";
        [Required][Display(Name = "New Password")][DataType(DataType.Password)][MinLength(4)]
        public string NewPassword { get; set; } = "";
        [Required][Display(Name = "Confirm Password")][DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
