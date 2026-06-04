using System.ComponentModel.DataAnnotations;
namespace SomaAfrika.Models
{
    public class Tag
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public ICollection<TextbookTag> TextbookTags { get; set; } = new List<TextbookTag>();
    }
}
