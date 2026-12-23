using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IRentalService
{
    Task<OperationResult> RentAsync(int movieId, int customerId);
    Task<OperationResult> ReturnAsync(int rentalId, int customerId);
    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);

    // Requêtes 9 à 12 de l'énoncé
    Task<List<RentalHistoryVm>> GetLastRentalsAsync(int customerId, int n);
    Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top);
    Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
}
