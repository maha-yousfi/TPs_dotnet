using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class MovieCustomerController : Controller
{
    // GET /MovieCustomer/Index/1 : un film et les clients qui l'ont réservé
    public IActionResult Index(int id = 1)
    {
        var movie = StaticData.Movies.FirstOrDefault(m => m.Id == id);
        if (movie is null) return NotFound();

        var customerIds = StaticData.Reservations.GetValueOrDefault(id, []);

        return View(new MovieCustomerViewModel
        {
            Movie = movie,
            Customers = StaticData.Customers.Where(c => customerIds.Contains(c.Id)).ToList()
        });
    }

    // GET /MovieCustomer/CustomerDetails/2
    public IActionResult CustomerDetails(int id)
    {
        var customer = StaticData.Customers.FirstOrDefault(c => c.Id == id);
        return Content(customer?.Name ?? "Client introuvable");
    }
}
