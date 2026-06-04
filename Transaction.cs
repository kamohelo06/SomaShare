using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SomaAfrika.Models
{
    public class Transaction
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        public int OfferId { get; set; }
        public Offer Offer { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public string PaymentMethod { get; set; } = "Cash on Meetup";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
