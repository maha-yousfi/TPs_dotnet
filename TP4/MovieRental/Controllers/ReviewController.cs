using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

[Authorize]
public class ReviewController : Controller
{
    private readonly IReviewService _reviews;
    private readonly IMovieService _movies;

    public ReviewController(IReviewService reviews, IMovieService movies)
    {
        _reviews = reviews;
        _movies = movies;
    }

    // POST /Review/Create/{id du film}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int id, [Bind(Prefix = "ReviewForm")] ReviewFormViewModel form)
    {
        if (await _movies.GetAsync(id) is null) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _reviews.AddAsync(id, form);
            if (!result.Success) TempData["Error"] = result.Error;
        }
        else
        {
            TempData["Error"] = string.Join(" ",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        }

        return RedirectToAction("Details", "Movie", new { id });
    }
}
