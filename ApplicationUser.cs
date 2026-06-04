using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace SomaAfrika.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required] public string FullName { get; set; } = "";
        [Required] public string Campus { get; set; } = "";
        public int TrustScore { get; set; } = 0;
    }
}
