using System.ComponentModel.DataAnnotations;
namespace SomaAfrika.Models
{
    public class Wishlist
    {
        [Key] public int Id { get; set; }
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public int TextbookId { get; set; }
        public Textbook Textbook { get; set; } = null!;
        public DateTime AddedAt { get; set; } = DateTime.Now;
    }
}
