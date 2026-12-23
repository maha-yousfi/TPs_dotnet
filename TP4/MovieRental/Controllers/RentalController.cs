using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentals, ICustomerService customers, UserManager<ApplicationUser> userManager)
    {
        _rentals = rentals;
        _customers = customers;
        _userManager = userManager;
    }

    // [Authorize] garantit qu'un utilisateur est connecté.
    private string UserId => _userManager.GetUserId(User)!;

    public async Task<IActionResult> MesLocations()
    {
        var customerId = await _customers.GetCustomerIdAsync(UserId);
        return View(customerId is int id ? await _rentals.GetRentalHistoryAsync(id) : []);
    }

    // 404 et non 403 pour la location d'un autre client : on ne révèle pas qu'elle existe.
    public async Task<IActionResult> Details(int id)
    {
        var customerId = await _customers.GetCustomerIdAsync(UserId);
        if (customerId is null) return NotFound();

        var rental = await _rentals.GetRentalAsync(id, customerId.Value);
        return rental is null ? NotFound() : View(rental);
    }

    [HttpPost("/Rental/Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var customerId = await _customers.EnsureForUserAsync(UserId);
        var result = await _rentals.RentAsync(movieId, customerId);
        if (result.Success)
        {
            TempData["Success"] = "Film loué.";
            return RedirectToAction(nameof(MesLocations));
        }

        TempData["Error"] = result.Error;
        return RedirectToAction("Details", "Movie", new { id = movieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rendre(int id)
    {
        var customerId = await _customers.GetCustomerIdAsync(UserId);
        if (customerId is null) return NotFound();

        var result = await _rentals.ReturnAsync(id, customerId.Value);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(MesLocations));
    }
}
