using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IReviewService
{
    // null si MongoDB ne répond pas
    Task<MovieReviewsVm?> GetForMovieAsync(int movieId);
    Task<OperationResult> AddAsync(int movieId, ReviewFormViewModel form);
}
