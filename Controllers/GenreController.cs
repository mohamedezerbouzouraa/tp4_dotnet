using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genres;

        public GenreController(IGenreService genres) => _genres = genres;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
            => View(await _genres.GetAllAsync());

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);

            await _genres.CreateAsync(genre.Name);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var genre = await _genres.GetByIdAsync(id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
            {
                genre.Id = id;
                return View(genre);
            }

            if (!await _genres.UpdateAsync(id, genre.Name)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var genre = await _genres.GetByIdAsync(id);
            if (genre == null) return NotFound();

            ViewBag.CanDelete = await _genres.CanDeleteGenreAsync(id);
            return View(genre);
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!await _genres.DeleteAsync(id))
            {
                TempData["GenreError"] = "Ce genre contient des films et ne peut pas être supprimé.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
