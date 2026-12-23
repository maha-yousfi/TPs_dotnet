using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IMovieService
{
    // Requêtes 1 à 5 et 7 de l'énoncé
    Task<List<Movie>> GetByGenreNameAsync(string genreName);
    Task<List<Movie>> GetAllSortedAsync();
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
    Task<PagedResult<MovieListItemVm>> GetAvailableByGenreAsync(Guid genreId, string sort, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);

    // Comparaison du SQL : ToList() au bon endroit, puis trop tôt
    PaginationSql GetPaginationSql(Guid genreId, int page, int pageSize);

    Task<Movie?> GetAsync(int id);
    Task<OperationResult> CreateAsync(Movie movie);
    Task<OperationResult> UpdateAsync(int id, string name, Guid genreId);
    Task<OperationResult> DeleteAsync(int id);
}
