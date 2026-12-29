using MovieRental.Models;

namespace MovieRental.Services
{
    public class ReviewSummary
    {
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double? Average { get; set; }
    }

    public interface IReviewService
    {
        Task<ReviewSummary> GetSummaryAsync(int movieId);
        Task AddAsync(int movieId, string author, ReviewInputModel input);
    }
}
