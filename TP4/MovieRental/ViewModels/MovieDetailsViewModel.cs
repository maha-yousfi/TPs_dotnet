using System.ComponentModel.DataAnnotations;
using MovieRental.Models;

namespace MovieRental.ViewModels;

public class MovieDetailsViewModel
{
    public required Movie Movie { get; init; }

    // null si le serveur MongoDB ne répond pas
    public MovieReviewsVm? Reviews { get; init; }

    public ReviewFormViewModel ReviewForm { get; init; } = new();
}

public class ReviewFormViewModel
{
    [Display(Name = "Note")]
    [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
    public int Rating { get; set; } = 5;

    [Display(Name = "Commentaire")]
    [StringLength(1000, ErrorMessage = "Le commentaire ne doit pas dépasser {1} caractères.")]
    public string? Comment { get; set; }

    [Display(Name = "Étiquettes (séparées par des virgules)")]
    public string? Tags { get; set; }

    [Display(Name = "Langue")]
    public string? Language { get; set; }

    [Display(Name = "Contient un spoiler")]
    public bool IsSpoiler { get; set; }
}
