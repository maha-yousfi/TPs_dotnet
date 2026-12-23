using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models;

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

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
