using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MovieRental.Models;

namespace MovieRental.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IMongoClient client, IOptions<MongoSettings> options)
        {
            var settings = options.Value;
            _reviews = client.GetDatabase(settings.DatabaseName)
                .GetCollection<Review>(settings.ReviewsCollection);
        }

        public async Task<List<Review>> GetByMovieAsync(int movieId)
            => await _reviews
                .Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();

        public async Task AddAsync(Review review)
            => await _reviews.InsertOneAsync(review);
    }
}
