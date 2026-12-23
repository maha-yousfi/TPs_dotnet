using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace ASPCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rental;
    private readonly RentalService _rentals;
    private readonly ReviewService _reviews;

    public MovieController(ApplicationDbContext db, RentalDbContext rental,
        RentalService rentals, ReviewService reviews)
    {
        _db = db;
        _rental = rental;
        _rentals = rentals;
        _reviews = reviews;
    }

    // GET /Movie?sortOrder=name_desc&page=2&pageSize=5
    public async Task<IActionResult> Index(string sortOrder = "id", int page = 1, int pageSize = 5)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var total = await _db.Movies.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var movies = _db.Movies.AsNoTracking().Include(m => m.Genre);

        // ThenBy(Id) : ordre stable d'une page à l'autre quand deux valeurs sont égales.
        IQueryable<Movie> sorted = sortOrder switch
        {
            "id_desc" => movies.OrderByDescending(m => m.Id),
            "name" => movies.OrderBy(m => m.Name).ThenBy(m => m.Id),
            "name_desc" => movies.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
            "genre" => movies.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Id),
            "genre_desc" => movies.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Id),
            _ => movies.OrderBy(m => m.Id)
        };

        return View(new MovieIndexViewModel
        {
            Movies = await sorted.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        });
    }

    public Task<IActionResult> Details(int id) => ShowDetailsAsync(id, new ReviewFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await _rentals.RentAsync(id, customerId);
        if (result.Success) TempData["Success"] = "Film loué.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, [Bind(Prefix = "ReviewForm")] ReviewFormViewModel form)
    {
        if (!ModelState.IsValid) return await ShowDetailsAsync(id, form);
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
                Language = form.Language,
                IsSpoiler = form.IsSpoiler,
                CreatedAt = DateTime.UtcNow
            });
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            return await ShowDetailsAsync(id, form);
        }

        return RedirectToAction(nameof(Details), new { id });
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
        await ValidateGenreAsync(movie.GenreId);
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        movie.IsAvailable = true;
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie is null) return NotFound();

        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie input)
    {
        if (id != input.Id) return NotFound();

        await ValidateGenreAsync(input.GenreId);
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync(input.GenreId);
            return View(input);
        }

        // On modifie l'entité suivie : EF n'envoie que les colonnes changées,
        // et IsAvailable (absent du formulaire) n'est pas écrasé.
        var movie = await _db.Movies.FindAsync(id);
        if (movie is null) return NotFound();

        movie.Name = input.Name;
        movie.GenreId = input.GenreId;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Ce film vient d'être modifié ou loué. Vérifiez puis réessayez.");
            await LoadGenresAsync(input.GenreId);
            return View(input);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await FindWithGenreAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await FindWithGenreAsync(id);
        if (movie is null) return RedirectToAction(nameof(Index));

        // Les locations sont dans une autre base : aucune clé étrangère ne protège
        // un film loué, la règle est donc vérifiée ici.
        if (!movie.IsAvailable)
        {
            ModelState.AddModelError("", "Ce film est loué, il ne peut pas être supprimé.");
            return View(movie);
        }

        // movie contient le RowVersion lu : la suppression échoue si le film vient d'être loué.
        movie.Genre = null;
        _db.Movies.Remove(movie);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Ce film vient d'être modifié ou loué, il n'a pas été supprimé.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return RedirectToAction(nameof(Index));
    }

    // Le film vient de SQL Server, ses avis et leur moyenne viennent de MongoDB.
    private async Task<IActionResult> ShowDetailsAsync(int id, ReviewFormViewModel form)
    {
        var movie = await FindWithGenreAsync(id);
        if (movie is null) return NotFound();

        var model = new MovieDetailsViewModel { Movie = movie, ReviewForm = form };
        try
        {
            model.Reviews = await _reviews.GetByMovieAsync(id);
            model.AverageRating = await _reviews.GetAverageRatingAsync(id);
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            model.ReviewsAvailable = false;
        }

        if (movie.IsAvailable)
            ViewBag.Customers = new SelectList(
                await _rental.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
                nameof(Customer.Id), nameof(Customer.Name));

        return View(nameof(Details), model);
    }

    private Task<Movie?> FindWithGenreAsync(int id)
        => _db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

    private async Task LoadGenresAsync(Guid? selected = null)
    {
        var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
        ViewBag.Genres = new SelectList(genres, nameof(Genre.Id), nameof(Genre.Name), selected);
    }

    private async Task ValidateGenreAsync(Guid genreId)
    {
        if (!await _db.Genres.AnyAsync(g => g.Id == genreId))
            ModelState.AddModelError(nameof(Movie.GenreId), "Choisissez un genre.");
    }
}
