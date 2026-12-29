using MovieRental.Models;

namespace MovieRental.Services
{
    public interface IGenreService
    {
        Task<List<Genre>> GetAllAsync();
        Task<Genre?> GetByIdAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
        Task<Genre> CreateAsync(string name);
        Task<bool> UpdateAsync(Guid id, string name);
        Task<bool> CanDeleteGenreAsync(Guid genreId);
        Task<bool> DeleteAsync(Guid id);
    }
}
