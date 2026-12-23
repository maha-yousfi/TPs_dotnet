using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre {2} et {1} caractères.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Genre")]
    [Required(ErrorMessage = "Choisissez un genre.")]
    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }

    [Display(Name = "Disponible")]
    public bool IsAvailable { get; set; } = true;

    // Concurrence optimiste : SQL Server change cette valeur à chaque UPDATE, et EF l'ajoute
    // au WHERE. Si la ligne a changé depuis la lecture, SaveChanges lève une exception.
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
