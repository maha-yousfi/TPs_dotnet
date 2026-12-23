using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movies;
    private readonly IGenreService _genres;
    private readonly IReviewService _reviews;
    private readonly ICustomerService _customers;

    public MovieController(IMovieService movies, IGenreService genres, IReviewService reviews, ICustomerService customers)
    {
        _movies = movies;
        _genres = genres;
        _reviews = reviews;
        _customers = customers;
    }

    // GET /Movie?keyword=inter&genreId=...&onlyAvailable=true
    public async Task<IActionResult> Index(string? keyword, Guid? genreId, bool onlyAvailable = false)
    {
        await LoadGenresAsync(genreId);
        return View(new MovieIndexViewModel
        {
            Movies = await _movies.SearchAsync(keyword, genreId, onlyAvailable),
            Keyword = keyword,
            GenreId = genreId,
            OnlyAvailable = onlyAvailable
        });
    }

    // GET /Movie/Available/{id du genre}?sort=name_desc&page=2
    public async Task<IActionResult> Available(Guid id, string sort = "name", int page = 1, int pageSize = 5)
    {
        var genre = await _genres.GetAsync(id);
        if (genre is null) return NotFound();

        return View(new AvailableMoviesViewModel
        {
            Genre = genre,
            Movies = await _movies.GetAvailableByGenreAsync(id, sort, page, pageSize),
            Sort = sort
        });
    }

    // Le film vient de SQL Server, ses avis viennent de MongoDB.
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _movies.GetAsync(id);
        if (movie is null) return NotFound();

        ViewBag.Customers = new SelectList(await _customers.GetListAsync(), "Id", "Name");
        return View(new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetForMovieAsync(id)
        });
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            var result = await _movies.CreateAsync(movie);
            if (result.Success) return RedirectToAction(nameof(Index));
            ModelState.AddModelError("", result.Error!);
        }

        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _movies.GetAsync(id);
        if (movie is null) return NotFound();

        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _movies.UpdateAsync(id, movie.Name, movie.GenreId);
            if (result.Success) return RedirectToAction(nameof(Index));
            ModelState.AddModelError("", result.Error!);
        }

        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _movies.GetAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _movies.DeleteAsync(id);
        if (result.Success) return RedirectToAction(nameof(Index));

        TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadGenresAsync(Guid? selected = null)
        => ViewBag.Genres = new SelectList(
            await _genres.GetAllAsync(), nameof(Genre.Id), nameof(Genre.Name), selected);
}
