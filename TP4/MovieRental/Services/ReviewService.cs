using MongoDB.Driver;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviews;

    public ReviewService(IReviewRepository reviews) => _reviews = reviews;

    public async Task<MovieReviewsVm?> GetForMovieAsync(int movieId)
    {
        try
        {
            return new MovieReviewsVm(
                await _reviews.GetByMovieAsync(movieId),
                await _reviews.GetAverageRatingAsync(movieId));
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            return null;
        }
    }

    public async Task<OperationResult> AddAsync(int movieId, ReviewFormViewModel form)
    {
        var tags = form.Tags?.Split(',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        try
        {
            await _reviews.AddAsync(new Review
            {
                MovieId = movieId,
                Rating = form.Rating,
                Comment = form.Comment,
                Tags = tags is { Count: > 0 } ? tags : null,
                Language = form.Language,
                IsSpoiler = form.IsSpoiler,
                CreatedAt = DateTime.UtcNow
            });
            return new OperationResult();
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            return new OperationResult("MongoDB ne répond pas : l'avis n'a pas été enregistré.");
        }
    }
}
