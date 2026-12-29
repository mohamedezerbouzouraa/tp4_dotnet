using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly ICatalogRepository<Genre> _genres;
        private readonly IUnitOfWork<CatalogDbContext> _uow;

        public MovieService(
            IMovieRepository movies,
            ICatalogRepository<Genre> genres,
            IUnitOfWork<CatalogDbContext> uow)
        {
            _movies = movies;
            _genres = genres;
            _uow = uow;
        }

        public async Task<Movie?> GetByIdAsync(int id)
            => await _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie> CreateAsync(string name, Guid genreId)
        {
            var movie = new Movie { Name = name, GenreId = genreId, IsAvailable = true };
            await _movies.AddAsync(movie);
            await _uow.SaveChangesAsync();
            return movie;
        }

        public async Task<bool> UpdateAsync(int id, string name, Guid genreId)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null)
            {
                return false;
            }

            movie.Name = name;
            movie.GenreId = genreId;
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null)
            {
                return false;
            }

            _movies.Remove(movie);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<List<Movie>> GetByGenreNameAsync(string genreName)
            => await _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .Where(m => m.Genre!.Name == genreName)
                .ToListAsync();

        public async Task<List<Movie>> GetAllOrderedAsync()
            => await _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();

        public async Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
            => await _movies.GetByGenreAsync(genreId);

        public async Task<PagedResult<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize)
            => await GetPagedAsync(null, genreId, true, sortOrder, page, pageSize);

        public async Task<PagedResult<Movie>> GetPagedAsync(
            string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page, int pageSize)
        {
            pageSize = Math.Clamp(pageSize, 1, 50);
            page = Math.Max(page, 1);

            var query = BuildQuery(keyword, genreId, onlyAvailable);
            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            page = Math.Min(page, totalPages);

            var items = await Order(query, sortOrder)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Movie>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<List<MovieListItemVm>> GetMovieListAsync()
            => await _movies.Query()
                .AsNoTracking()
                .OrderBy(m => m.Name)
                .Select(m => new MovieListItemVm
                {
                    Name = m.Name,
                    GenreName = m.Genre!.Name,
                    IsAvailable = m.IsAvailable
                })
                .ToListAsync();

        public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
        {
            var counts = await _movies.Query()
                .AsNoTracking()
                .GroupBy(m => m.GenreId)
                .Select(g => new { GenreId = g.Key, Count = g.Count() })
                .ToListAsync();

            var countByGenre = counts.ToDictionary(c => c.GenreId, c => c.Count);

            var genres = await _genres.GetAllAsync();

            return genres
                .Select(g => new GenreCountVm
                {
                    GenreName = g.Name,
                    MovieCount = countByGenre.TryGetValue(g.Id, out var count) ? count : 0
                })
                .OrderByDescending(x => x.MovieCount)
                .ThenBy(x => x.GenreName)
                .ToList();
        }

        public async Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
            => await BuildQuery(keyword, genreId, onlyAvailable)
                .OrderBy(m => m.Name)
                .ToListAsync();

        public string GetAvailableByGenreSql(Guid genreId, string? sortOrder, int page, int pageSize)
            => Order(BuildQuery(null, genreId, true), sortOrder)
                .Skip((Math.Max(page, 1) - 1) * pageSize)
                .Take(pageSize)
                .ToQueryString();

        public string GetToListTooEarlySql()
            => _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .ToQueryString();

        public async Task<List<Movie>> GetAvailableByGenreToListTooEarlyAsync(
            Guid genreId, string? sortOrder, int page, int pageSize)
        {
            var all = await _movies.Query()
                .AsNoTracking()
                .Include(m => m.Genre)
                .ToListAsync();

            return all
                .Where(m => m.IsAvailable && m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Id)
                .Skip((Math.Max(page, 1) - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        private IQueryable<Movie> BuildQuery(string? keyword, Guid? genreId, bool onlyAvailable)
        {
            var query = _movies.Query().AsNoTracking().Include(m => m.Genre).AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(k));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return query;
        }

        private static IOrderedQueryable<Movie> Order(IQueryable<Movie> query, string? sortOrder)
            => (sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            }).ThenBy(m => m.Id);
    }
}
