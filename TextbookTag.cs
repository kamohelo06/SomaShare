namespace SomaAfrika.Models
{
    public class TextbookTag
    {
        public int TextbookId { get; set; }
        public Textbook Textbook { get; set; } = null!;
        public int TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}
