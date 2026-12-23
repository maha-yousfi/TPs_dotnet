using System.ComponentModel.DataAnnotations;
using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ASPCoreFirstApp.ViewModels;

public class MovieReviewsViewModel
{
    [ValidateNever]
    public Movie Movie { get; set; } = null!;

    [ValidateNever]
    public List<Review> Reviews { get; set; } = [];

    // false si le serveur MongoDB ne répond pas
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Note")]
    [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
    public int Rating { get; set; } = 5;

    [Display(Name = "Commentaire")]
    public string? Comment { get; set; }

    [Display(Name = "Étiquettes (séparées par des virgules)")]
    public string? Tags { get; set; }
}
