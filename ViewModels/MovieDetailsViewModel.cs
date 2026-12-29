using MovieRental.Models;

namespace MovieRental.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double? AverageRating { get; set; }
        public ReviewInputModel NewReview { get; set; } = new ReviewInputModel();
        public bool ReviewsUnavailable { get; set; }
    }
}
