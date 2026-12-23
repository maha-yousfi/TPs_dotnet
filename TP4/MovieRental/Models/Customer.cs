using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Models;

// UserId unique : un compte ne peut pas avoir deux clients (les clients sans compte ont null).
[Index(nameof(UserId), IsUnique = true)]
public class Customer
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser {1} caractères.")]
    public string Name { get; set; } = "";

    [Display(Name = "E-mail")]
    [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
    public string? Email { get; set; }

    [Display(Name = "Type d'abonnement")]
    public int MembershipTypeId { get; set; }
    public MembershipType? MembershipType { get; set; }

    // Compte associé, dans la base Identity : pas de clé étrangère possible.
    [StringLength(450)]
    public string? UserId { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
