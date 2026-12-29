using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services
{
    public class GenreService : IGenreService
    {
        private readonly ICatalogRepository<Genre> _genres;
        private readonly IMovieRepository _movies;
        private readonly IUnitOfWork<CatalogDbContext> _uow;

        public GenreService(
            ICatalogRepository<Genre> genres,
            IMovieRepository movies,
            IUnitOfWork<CatalogDbContext> uow)
        {
            _genres = genres;
            _movies = movies;
            _uow = uow;
        }

        public async Task<List<Genre>> GetAllAsync()
            => await _genres.Query().AsNoTracking().OrderBy(g => g.Name).ToListAsync();

        public async Task<Genre?> GetByIdAsync(Guid id)
            => await _genres.Query().AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);

        public async Task<bool> ExistsAsync(Guid id)
            => await _genres.Query().AnyAsync(g => g.Id == id);

        public async Task<Genre> CreateAsync(string name)
        {
            var genre = new Genre { Id = Guid.NewGuid(), Name = name };
            await _genres.AddAsync(genre);
            await _uow.SaveChangesAsync();
            return genre;
        }

        public async Task<bool> UpdateAsync(Guid id, string name)
        {
            var genre = await _genres.GetByIdAsync(id);
            if (genre == null)
            {
                return false;
            }

            genre.Name = name;
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CanDeleteGenreAsync(Guid genreId)
            => await _movies.Query().AllAsync(m => m.GenreId != genreId);

        public async Task<bool> DeleteAsync(Guid id)
        {
            if (!await CanDeleteGenreAsync(id))
            {
                return false;
            }

            var genre = await _genres.GetByIdAsync(id);
            if (genre == null)
            {
                return false;
            }

            _genres.Remove(genre);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
