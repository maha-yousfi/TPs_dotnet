using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class CustomerService : ICustomerService
{
    private const int StandardMembershipId = 1; // seed de RentalDbContext

    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> memberships,
        UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _memberships = memberships;
        _userManager = userManager;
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

    public async Task<int?> GetCustomerIdAsync(string userId)
        => (await _userManager.FindByIdAsync(userId))?.CustomerId;

    // Peut être rappelée sans risque : appelée à l'inscription, puis avant chaque location.
    // Si une écriture a échoué la première fois, l'appel suivant reprend où on s'était arrêté.
    public async Task<int> EnsureForUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("Compte introuvable.");
        if (user.CustomerId is int existing) return existing;

        // Le client existe déjà si seule l'écriture dans la base Identity avait échoué.
        var customer = await FindByUserAsync(userId);
        if (customer is null)
        {
            var name = user.Email!.Length > 100 ? user.Email[..100] : user.Email;
            customer = new Customer
            {
                Name = name,
                Email = user.Email,
                MembershipTypeId = StandardMembershipId,
                UserId = userId
            };
            await _customers.AddAsync(customer);
            try
            {
                await _customers.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // L'index unique a refusé un doublon : une autre requête vient de créer le client.
                _customers.Remove(customer);
                customer = await FindByUserAsync(userId);
                if (customer is null) throw;
            }
        }

        user.CustomerId = customer.Id;
        await _userManager.UpdateAsync(user);
        return customer.Id;
    }

    private Task<Customer?> FindByUserAsync(string userId)
        => _customers.Query().FirstOrDefaultAsync(c => c.UserId == userId);
}
