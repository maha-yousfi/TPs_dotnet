using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace ASPCoreFirstApp.Controllers;

// Le film vient de SQL Server, ses avis viennent de MongoDB.
public class ReviewController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ReviewService _reviews;

    public ReviewController(ApplicationDbContext db, ReviewService reviews)
    {
        _db = db;
        _reviews = reviews;
    }

    // GET /Review/Index/1 (id = id du film)
    public Task<IActionResult> Index(int id) => ShowAsync(id, new MovieReviewsViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(int id, [Bind("Rating,Comment,Tags")] MovieReviewsViewModel form)
    {
        if (!ModelState.IsValid) return await ShowAsync(id, form);
        if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();

        var tags = form.Tags?.Split(',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        try
        {
            await _reviews.AddAsync(new Review
            {
                MovieId = id,
                Rating = form.Rating,
                Comment = form.Comment,
                Tags = tags is { Count: > 0 } ? tags : null,
                CreatedAt = DateTime.UtcNow
            });
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            return await ShowAsync(id, form);
        }

        return RedirectToAction(nameof(Index), new { id });
    }

    private async Task<IActionResult> ShowAsync(int movieId, MovieReviewsViewModel model)
    {
        var movie = await _db.Movies.FindAsync(movieId);
        if (movie is null) return NotFound();
        model.Movie = movie;

        try
        {
            model.Reviews = await _reviews.GetByMovieAsync(movieId);
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            model.IsAvailable = false;
        }

        return View(nameof(Index), model);
    }
}
