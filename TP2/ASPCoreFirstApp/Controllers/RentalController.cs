using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers;

// Utilise les deux contextes : le catalogue (CinemaDb) et la location (RentalDb).
public class RentalController : Controller
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;

    public RentalController(ApplicationDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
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

    public async Task<IActionResult> Create()
    {
        await LoadListsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MovieId,CustomerId")] Rental rental)
    {
        if (!await _rental.Customers.AnyAsync(c => c.Id == rental.CustomerId))
            ModelState.AddModelError(nameof(Rental.CustomerId), "Choisissez un client.");

        // Réservation atomique : un seul client peut passer IsAvailable de true à false.
        if (ModelState.IsValid && !await SetAvailabilityAsync(rental.MovieId, false))
            ModelState.AddModelError(nameof(Rental.MovieId), "Ce film n'est pas disponible.");

        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return View(rental);
        }

        rental.RentedAt = DateTime.UtcNow;
        _rental.Rentals.Add(rental);
        try
        {
            await _rental.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Pas de transaction commune aux deux bases : on annule la première écriture à la main.
            await SetAvailabilityAsync(rental.MovieId, true);
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // Retour du film : la location est supprimée et le film redevient disponible.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var rental = await _rental.Rentals.FindAsync(id);
        if (rental is null) return RedirectToAction(nameof(Index));

        _rental.Rentals.Remove(rental);
        await _rental.SaveChangesAsync();
        await SetAvailabilityAsync(rental.MovieId, true);
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> SetAvailabilityAsync(int movieId, bool available)
        => await _catalog.Movies
            .Where(m => m.Id == movieId && m.IsAvailable != available)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, available)) == 1;

    private async Task LoadListsAsync()
    {
        ViewBag.Movies = new SelectList(
            await _catalog.Movies.AsNoTracking().Where(m => m.IsAvailable).OrderBy(m => m.Name).ToListAsync(),
            nameof(Movie.Id), nameof(Movie.Name));
        ViewBag.Customers = new SelectList(
            await _rental.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            nameof(Customer.Id), nameof(Customer.Name));
    }
}
