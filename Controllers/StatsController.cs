using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Services;

namespace MovieRental.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatsController : Controller
    {
        private readonly IMovieService _movies;
        private readonly IRentalService _rentals;

        public StatsController(IMovieService movies, IRentalService rentals)
        {
            _movies = movies;
            _rentals = rentals;
        }

        public async Task<IActionResult> Index()
        {
            var movieList = await _movies.GetMovieListAsync();
            var countByGenre = await _movies.GetMovieCountByGenreAsync();
            var mostRented = await _rentals.GetMostRentedMoviesAsync(5);
            var neverRented = (await _rentals.GetNeverRentedMoviesAsync()).Select(m => m.Name).ToList();
            var average = await _rentals.GetAverageRentalsPerCustomerAsync();

            return Json(new
            {
                movieList,
                countByGenre,
                mostRented,
                neverRented,
                averageRentalsPerCustomer = average
            });
        }

        public async Task<IActionResult> Sql(Guid genreId, int page = 2, int pageSize = 5)
        {
            var paged = _movies.GetAvailableByGenreSql(genreId, "name", page, pageSize);
            var early = _movies.GetToListTooEarlySql();

            await _movies.GetAvailableByGenreToListTooEarlyAsync(genreId, "name", page, pageSize);

            return Content(
                "SQL avec pagination dans la base (Skip/Take avant ToListAsync) :\n\n" + paged +
                "\n\nSQL avec ToList placé trop tôt (tout le catalogue est chargé) :\n\n" + early,
                "text/plain");
        }
    }
}
