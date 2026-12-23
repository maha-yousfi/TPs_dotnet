using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;

    public CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> memberships)
    {
        _customers = customers;
        _memberships = memberships;
    }

    public Task<List<CustomerRowViewModel>> GetListAsync()
        => _customers.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerRowViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType.DiscountPercent
            })
            .ToListAsync();

    public Task<List<MembershipType>> GetMembershipTypesAsync() => _memberships.GetAllAsync();

    public async Task<OperationResult> CreateAsync(Customer customer)
    {
        if (await _memberships.GetByIdAsync(customer.MembershipTypeId) is null)
            return new OperationResult("Choisissez un type d'abonnement.");

        await _customers.AddAsync(customer);
        await _customers.SaveChangesAsync();
        return new OperationResult();
    }
}
