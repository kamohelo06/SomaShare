namespace SomaAfrika.Models
{
    public class TextbookFilterViewModel
    {
        public List<Textbook> Textbooks { get; set; } = new();
        public string? Search { get; set; }
        public string? Condition { get; set; }
        public string? Campus { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
