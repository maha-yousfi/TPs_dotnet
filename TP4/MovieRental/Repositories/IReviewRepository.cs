using MovieRental.Models;

namespace MovieRental.Repositories;

// N'hérite pas de IGenericRepository : MongoDB n'a ni DbSet, ni suivi des entités, ni SaveChanges.
public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task<double?> GetAverageRatingAsync(int movieId);
    Task AddAsync(Review review);
}
