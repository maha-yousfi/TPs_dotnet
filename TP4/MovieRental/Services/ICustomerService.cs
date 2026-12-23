using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface ICustomerService
{
    Task<List<CustomerRowViewModel>> GetListAsync();
    Task<List<MembershipType>> GetMembershipTypesAsync();
    Task<OperationResult> CreateAsync(Customer customer);

    // Renvoie l'Id du client lié au compte, et crée ce client s'il n'existe pas encore.
    Task<int> EnsureForUserAsync(string userId);

    // null si le compte n'a pas (encore) de client
    Task<int?> GetCustomerIdAsync(string userId);
}
