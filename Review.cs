using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SomaAfrika.Models
{
    public class Review
    {
        [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
        [Range(1, 5)] public int Rating { get; set; }
        [StringLength(500)] public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ReviewerId { get; set; } = "";
        public ApplicationUser Reviewer { get; set; } = null!;
        public string ReviewedUserId { get; set; } = "";
        public ApplicationUser ReviewedUser { get; set; } = null!;
    }
}
