using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MovieRental.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string City { get; set; } = "";

    // Client dans RentalDbContext. Autre base : SQL Server n'accepte pas de clé étrangère
    // entre deux bases, c'est donc un simple identifiant. null : client pas encore créé.
    public int? CustomerId { get; set; }
}
