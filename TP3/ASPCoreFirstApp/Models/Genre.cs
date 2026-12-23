using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models;

public class Genre
{
    public Guid Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser {1} caractères.")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
