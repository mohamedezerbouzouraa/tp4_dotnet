using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviews;

        public ReviewService(IReviewRepository reviews) => _reviews = reviews;

        public async Task<ReviewSummary> GetSummaryAsync(int movieId)
        {
            var reviews = await _reviews.GetByMovieAsync(movieId);

            return new ReviewSummary
            {
                Reviews = reviews,
                Average = reviews.Count == 0 ? null : Math.Round(reviews.Average(r => r.Rating), 1)
            };
        }

        public async Task AddAsync(int movieId, string author, ReviewInputModel input)
        {
            var tags = (input.Tags ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            await _reviews.AddAsync(new Review
            {
                MovieId = movieId,
                Author = author,
                Rating = input.Rating,
                Comment = input.Comment,
                Tags = tags,
                Spoiler = input.Spoiler,
                Language = input.Language
            });
        }
    }
}
