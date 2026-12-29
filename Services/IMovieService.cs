using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services
{
    public interface IMovieService
    {
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie> CreateAsync(string name, Guid genreId);
        Task<bool> UpdateAsync(int id, string name, Guid genreId);
        Task<bool> DeleteAsync(int id);

        Task<List<Movie>> GetByGenreNameAsync(string genreName);
        Task<List<Movie>> GetAllOrderedAsync();
        Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
        Task<PagedResult<Movie>> GetAvailableByGenreAsync(Guid genreId, string? sortOrder, int page, int pageSize);
        Task<PagedResult<Movie>> GetPagedAsync(string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page, int pageSize);

        Task<List<MovieListItemVm>> GetMovieListAsync();
        Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
        Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);

        string GetAvailableByGenreSql(Guid genreId, string? sortOrder, int page, int pageSize);
        string GetToListTooEarlySql();
        Task<List<Movie>> GetAvailableByGenreToListTooEarlyAsync(Guid genreId, string? sortOrder, int page, int pageSize);
    }
}
