using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers;

// Les locations sont créées depuis la page Détails d'un film (MovieController.Rent).
public class RentalController : Controller
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;
    private readonly RentalService _rentals;

    public RentalController(ApplicationDbContext catalog, RentalDbContext rental, RentalService rentals)
    {
        _catalog = catalog;
        _rental = rental;
        _rentals = rentals;
    }

    public async Task<IActionResult> Index()
    {
        // Pas de jointure LINQ entre deux DbContext : deux requêtes, puis assemblage en mémoire.
        var rentals = await _rental.Rentals.AsNoTracking()
            .Include(r => r.Customer)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var movieNames = await _catalog.Movies
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return View(rentals.Select(r => new RentalRowViewModel
        {
            Id = r.Id,
            MovieName = movieNames.GetValueOrDefault(r.MovieId, "(film supprimé)"),
            CustomerName = r.Customer!.Name,
            RentedAt = r.RentedAt
        }).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        await _rentals.ReturnAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
