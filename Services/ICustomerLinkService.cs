using MovieRental.Models;

namespace MovieRental.Services
{
    public interface ICustomerLinkService
    {
        Task<int> GetOrCreateCustomerIdAsync(string userId);
        Task<int> EnsureCustomerAsync(ApplicationUser user, string? displayName = null);
    }
}
