using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services
{
    public class RentalService : IRentalService
    {
        private readonly IMovieRepository _movies;
        private readonly IRentalRepository<Rental> _rentals;
        private readonly IRentalRepository<Customer> _customers;
        private readonly IUnitOfWork<CatalogDbContext> _catalogUow;
        private readonly IUnitOfWork<RentalDbContext> _rentalUow;

        public RentalService(
            IMovieRepository movies,
            IRentalRepository<Rental> rentals,
            IRentalRepository<Customer> customers,
            IUnitOfWork<CatalogDbContext> catalogUow,
            IUnitOfWork<RentalDbContext> rentalUow)
        {
            _movies = movies;
            _rentals = rentals;
            _customers = customers;
            _catalogUow = catalogUow;
            _rentalUow = rentalUow;
        }

        public async Task<RentalResult> RentAsync(int movieId, int customerId)
        {
            var movie = await _movies.GetByIdAsync(movieId);
            if (movie == null)
            {
                return RentalResult.Fail("Film introuvable.");
            }

            if (!await _customers.Query().AnyAsync(c => c.Id == customerId))
            {
                return RentalResult.Fail("Client introuvable.");
            }

            var alreadyRented = await _rentals.Query()
                .AnyAsync(r => r.CustomerId == customerId && r.MovieId == movieId);
            if (alreadyRented)
            {
                return RentalResult.Fail("Vous avez déjà loué ce film.");
            }

            if (!movie.IsAvailable)
            {
                return RentalResult.Fail("Ce film n'est pas disponible.");
            }

            movie.IsAvailable = false;

            try
            {
                await _catalogUow.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return RentalResult.Fail("Ce film vient d'être loué par un autre client.");
            }
            catch (DbUpdateException)
            {
                return RentalResult.Fail("Impossible de mettre à jour le catalogue.");
            }

            try
            {
                await _rentals.AddAsync(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                });
                await _rentalUow.SaveChangesAsync();
            }
            catch (Exception)
            {
                try
                {
                    movie.IsAvailable = true;
                    await _catalogUow.SaveChangesAsync();
                }
                catch (Exception)
                {
                }

                return RentalResult.Fail("La location a échoué : l'opération a été annulée.");
            }

            return RentalResult.Ok();
        }

        public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentals.Query()
                .AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .ToListAsync();

            return await ToHistoryAsync(rentals);
        }

        public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId)
        {
            var rental = await _rentals.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);

            if (rental == null)
            {
                return null;
            }

            var history = await ToHistoryAsync(new List<Rental> { rental });
            return history.First();
        }

        public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
            => await _rentals.Query()
                .AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(n)
                .ToListAsync();

        public async Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top)
        {
            var grouped = await _rentals.Query()
                .AsNoTracking()
                .GroupBy(r => r.MovieId)
                .Select(g => new { MovieId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            var ids = grouped.Select(x => x.MovieId).ToList();
            var names = await _movies.Query()
                .AsNoTracking()
                .Where(m => ids.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            return grouped
                .Select(x => new MostRentedVm
                {
                    MovieId = x.MovieId,
                    MovieTitle = names.TryGetValue(x.MovieId, out var name) ? name : "Film supprimé",
                    RentalCount = x.Count
                })
                .ToList();
        }

        public async Task<List<Movie>> GetNeverRentedMoviesAsync()
        {
            var rentedIds = await _rentals.Query()
                .Select(r => r.MovieId)
                .Distinct()
                .ToListAsync();

            return await _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .Where(m => !rentedIds.Contains(m.Id))
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            var average = await _customers.Query()
                .AsNoTracking()
                .Select(c => (double?)c.Rentals.Count())
                .AverageAsync();

            return average ?? 0;
        }

        private async Task<List<RentalHistoryItemVm>> ToHistoryAsync(List<Rental> rentals)
        {
            var ids = rentals.Select(r => r.MovieId).Distinct().ToList();

            var names = await _movies.Query()
                .AsNoTracking()
                .Where(m => ids.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            return rentals
                .Select(r => new RentalHistoryItemVm
                {
                    RentalId = r.Id,
                    MovieId = r.MovieId,
                    MovieTitle = names.TryGetValue(r.MovieId, out var name) ? name : "Film supprimé",
                    RentedAt = r.RentedAt
                })
                .ToList();
        }
    }
}
