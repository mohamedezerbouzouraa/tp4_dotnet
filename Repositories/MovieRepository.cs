using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Repositories
{
    public class MovieRepository : GenericRepository<Movie, CatalogDbContext>, IMovieRepository
    {
        public MovieRepository(CatalogDbContext context) : base(context) { }

        public async Task<List<Movie>> GetByGenreAsync(Guid genreId)
            => await Set.AsNoTracking()
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();

        public async Task<List<Movie>> GetAvailableAsync()
            => await Set.AsNoTracking()
                .Include(m => m.Genre)
                .Where(m => m.IsAvailable)
                .ToListAsync();
    }
}
