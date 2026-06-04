using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SomaAfrika.Models
{
    public class WantedAd
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        [Required][StringLength(200)] public string Title { get; set; } = "";
        [StringLength(500)] public string Description { get; set; } = "";
        [StringLength(150)] public string Author { get; set; } = "";
        [StringLength(20)] public string ISBN { get; set; } = "";
        [StringLength(20)][Display(Name = "Course Code")] public string Course { get; set; } = "";
        [Range(0, 99999)][Display(Name = "Max Price (R)")] public decimal MaxPrice { get; set; }
        [StringLength(100)] public string Campus { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    }
}
