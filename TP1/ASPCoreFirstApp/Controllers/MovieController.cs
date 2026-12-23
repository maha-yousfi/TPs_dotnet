using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

// Question 4 : routage par attributs.
[Route("Movie")]
public class MovieController : Controller
{
    // GET /Movie  ou  /Movie/Index
    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index()
    {
        return View(StaticData.Movies);
    }

    // GET /Movie/Details/1
    [HttpGet("Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var movie = StaticData.Movies.FirstOrDefault(m => m.Id == id);
        return movie is null ? NotFound() : View(movie);
    }

    // GET /Movie/Edit/1
    [HttpGet("Edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        return Content("Test Id" + id);
    }

    // GET /Movie/released/2020/03  ou  /Movie/released/2020
    [HttpGet("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int? month, int year)
    {
        return Content(month is null
            ? $"Films sortis en {year}"
            : $"Films sortis en {month:00}/{year}");
    }
}
