using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface ICustomerService
{
    Task<List<CustomerRowViewModel>> GetListAsync();
    Task<List<MembershipType>> GetMembershipTypesAsync();
    Task<OperationResult> CreateAsync(Customer customer);
}
