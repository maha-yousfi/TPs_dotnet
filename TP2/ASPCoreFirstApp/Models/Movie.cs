using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Genre")]
    [Required(ErrorMessage = "Choisissez un genre.")]
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    [Display(Name = "Disponible")]
    public bool IsAvailable { get; set; } = true;
}
