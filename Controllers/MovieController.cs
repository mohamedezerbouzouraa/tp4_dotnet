using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movies;
        private readonly IGenreService _genres;
        private readonly IReviewService _reviews;

        public MovieController(
            IMovieService movies,
            IGenreService genres,
            IReviewService reviews)
        {
            _movies = movies;
            _genres = genres;
            _reviews = reviews;
        }

        [AllowAnonymous]
        [HttpGet("Movie")]
        [HttpGet("Movie/Index")]
        public async Task<IActionResult> Index(
            string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page = 1, int pageSize = 5)
        {
            sortOrder = string.IsNullOrEmpty(sortOrder) ? "name" : sortOrder;

            var result = await _movies.GetPagedAsync(keyword, genreId, onlyAvailable, sortOrder, page, pageSize);

            var genres = await _genres.GetAllAsync();

            return View(new MovieIndexViewModel
            {
                Result = result,
                Keyword = keyword,
                GenreId = genreId,
                OnlyAvailable = onlyAvailable,
                SortOrder = sortOrder,
                Genres = genres
                    .Select(g => new SelectListItem { Text = g.Name, Value = g.Id.ToString(), Selected = g.Id == genreId })
                    .ToList()
            });
        }

        [AllowAnonymous]
        [HttpGet("Movie/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();

            var model = new MovieDetailsViewModel { Movie = movie };

            try
            {
                var summary = await _reviews.GetSummaryAsync(id);
                model.Reviews = summary.Reviews;
                model.AverageRating = summary.Average;
            }
            catch (Exception)
            {
                model.ReviewsUnavailable = true;
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Movie/Create")]
        public async Task<IActionResult> Create()
        {
            await LoadGenres();
            return View(new Movie());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Movie/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!await _genres.ExistsAsync(movie.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                await LoadGenres(movie.GenreId);
                return View(movie);
            }

            await _movies.CreateAsync(movie.Name, movie.GenreId);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Movie/Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();

            await LoadGenres(movie.GenreId);
            return View(movie);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Movie/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,GenreId")] Movie input)
        {
            if (!await _genres.ExistsAsync(input.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                input.Id = id;
                await LoadGenres(input.GenreId);
                return View(input);
            }

            if (!await _movies.UpdateAsync(id, input.Name, input.GenreId)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Movie/Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Movie/Delete/{id:int}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movies.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost("Movie/AddReview/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, ReviewInputModel input)
        {
            if (await _movies.GetByIdAsync(id) == null) return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id });
            }

            var author = User.Identity?.Name ?? "Anonyme";

            try
            {
                await _reviews.AddAsync(id, author, input);
                TempData["ReviewSuccess"] = "Merci pour votre avis.";
            }
            catch (Exception)
            {
                TempData["ReviewError"] = "Impossible d'enregistrer l'avis : MongoDB est indisponible.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [AllowAnonymous]
        [HttpGet("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return Content(month.HasValue
                ? $"Films sortis en {month:00}/{year}"
                : $"Films sortis en {year}");
        }

        private async Task LoadGenres(Guid? selected = null)
        {
            var genres = await _genres.GetAllAsync();
            ViewBag.Genres = new SelectList(genres, nameof(Genre.Id), nameof(Genre.Name), selected);
        }
    }
}
