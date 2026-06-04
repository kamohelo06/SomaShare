namespace SomaAfrika.Models
{
    public class DashboardViewModel
    {
        public List<Textbook> MyListings { get; set; } = new();
        public List<Offer> MyOffers { get; set; } = new();
        public List<Transaction> MyTransactions { get; set; } = new();
        public List<Review> MyReviews { get; set; } = new();
        public List<WantedAd> MyWantedAds { get; set; } = new();
        public List<Wishlist> MyWishlist { get; set; } = new();
        public int TrustScore { get; set; }
    }
}
