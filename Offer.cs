using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SomaAfrika.Models
{
    public class Offer
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        [Range(0.01, 99999)] public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public int TextbookId { get; set; }
        public Textbook Textbook { get; set; } = null!;
        public string BuyerId { get; set; } = "";
        public ApplicationUser Buyer { get; set; } = null!;
        public int? WantedAdId { get; set; }
        public WantedAd? WantedAd { get; set; }
    }
}
