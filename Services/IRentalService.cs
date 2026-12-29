using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services
{
    public interface IRentalService
    {
        Task<RentalResult> RentAsync(int movieId, int customerId);
        Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
        Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId);
        Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
        Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top);
        Task<List<Movie>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
    }
}
