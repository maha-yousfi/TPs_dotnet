using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task<Genre?> GetAsync(Guid id);

    // Requêtes 6 et 8 de l'énoncé
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<bool> CanDeleteGenreAsync(Guid genreId);

    Task CreateAsync(Genre genre);
    Task<OperationResult> UpdateAsync(Guid id, string name);
    Task<OperationResult> DeleteAsync(Guid id);
}
