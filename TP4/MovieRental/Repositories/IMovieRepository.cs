using MovieRental.Models;

namespace MovieRental.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
    Task<Movie?> GetWithGenreAsync(int id);

    // UPDATE direct, sans charger l'entité.
    Task MakeAvailableAsync(int id);
}
