using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Services;

namespace MovieRental.Controllers;

public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;

    public RentalController(IRentalService rentals, ICustomerService customers)
    {
        _rentals = rentals;
        _customers = customers;
    }

    // Historique d'un client
    public async Task<IActionResult> Index(int customerId = 1)
    {
        ViewBag.CustomerId = customerId;
        ViewBag.Customers = new SelectList(await _customers.GetListAsync(), "Id", "Name", customerId);
        return View(await _rentals.GetRentalHistoryAsync(customerId));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var result = await _rentals.RentAsync(movieId, customerId);
        if (result.Success) return RedirectToAction(nameof(Index), new { customerId });

        TempData["Error"] = result.Error;
        return RedirectToAction("Details", "Movie", new { id = movieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id, int customerId)
    {
        var result = await _rentals.ReturnAsync(id, customerId);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index), new { customerId });
    }
}
