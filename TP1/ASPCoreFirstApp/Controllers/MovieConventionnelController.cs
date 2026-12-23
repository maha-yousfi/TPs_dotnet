using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

// Questions 1 à 3 : même action, mais aucune route ici.
// Tout est défini dans Program.cs (route "MovieByRelease").
public class MovieConventionnelController : Controller
{
    // GET /MovieConventionnel/released/2020/03
    public IActionResult ByRelease(int? month, int year)
    {
        return Content(month is null
            ? $"Films sortis en {year}"
            : $"Films sortis en {month:00}/{year}");
    }
}
