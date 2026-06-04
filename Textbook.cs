using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SomaAfrika.Models
{
    public class Textbook
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        [Required(ErrorMessage = "Title is required.")][StringLength(200)] public string Title { get; set; } = "";
        [StringLength(150)] public string Author { get; set; } = "";
        [StringLength(20)] public string ISBN { get; set; } = "";
        [StringLength(20)][Display(Name = "Course Code")] public string CourseCode { get; set; } = "";
        [Required(ErrorMessage = "Condition is required.")] public string Condition { get; set; } = "";
        [Required(ErrorMessage = "Price is required.")][Range(0.01, 99999)] public decimal Price { get; set; }
        [Required(ErrorMessage = "Campus is required.")][StringLength(100)] public string Campus { get; set; } = "";
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<TextbookTag> TextbookTags { get; set; } = new List<TextbookTag>();
        public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    }
}
