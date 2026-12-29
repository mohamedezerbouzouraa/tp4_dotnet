using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentals;
        private readonly ICustomerLinkService _customerLink;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(
            IRentalService rentals,
            ICustomerLinkService customerLink,
            UserManager<ApplicationUser> userManager)
        {
            _rentals = rentals;
            _customerLink = customerLink;
            _userManager = userManager;
        }

        [HttpPost("Rental/Louer/{movieId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Louer(int movieId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var customerId = await _customerLink.GetOrCreateCustomerIdAsync(userId);
            var result = await _rentals.RentAsync(movieId, customerId);

            if (!result.Success)
            {
                TempData["RentError"] = result.Error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }

            TempData["RentSuccess"] = "Location enregistrée avec succès.";
            return RedirectToAction(nameof(MesLocations));
        }

        [HttpGet("Rental/MesLocations")]
        public async Task<IActionResult> MesLocations()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var customerId = await _customerLink.GetOrCreateCustomerIdAsync(userId);
            return View(await _rentals.GetRentalHistoryAsync(customerId));
        }

        [HttpGet("Rental/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var customerId = await _customerLink.GetOrCreateCustomerIdAsync(userId);
            var rental = await _rentals.GetRentalDetailsAsync(id, customerId);
            if (rental == null) return NotFound();

            return View(rental);
        }
    }
}
