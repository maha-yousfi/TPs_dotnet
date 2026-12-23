using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

// Affiche le résultat des 12 requêtes de la partie I sur une seule page.
[Authorize(Roles = Roles.Admin)]
public class LinqController : Controller
{
    private readonly IMovieService _movies;
    private readonly IGenreService _genres;
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;

    public LinqController(IMovieService movies, IGenreService genres, IRentalService rentals, ICustomerService customers)
    {
        _movies = movies;
        _genres = genres;
        _rentals = rentals;
        _customers = customers;
    }

    // GET /Linq?genreId=...&customerId=1
    public async Task<IActionResult> Index(Guid? genreId, int? customerId)
    {
        var counts = await _genres.GetMovieCountByGenreAsync();
        var genre = counts.FirstOrDefault(g => g.Id == genreId) ?? counts.FirstOrDefault();
        if (genre is null) return RedirectToAction("Index", "Genre");

        var customers = await _customers.GetListAsync();
        var customer = customers.FirstOrDefault(c => c.Id == customerId) ?? customers.FirstOrDefault();

        ViewBag.Genres = new SelectList(counts, "Id", "Name", genre.Id);
        ViewBag.Customers = new SelectList(customers, "Id", "Name", customer?.Id);

        return View(new LinqViewModel
        {
            GenreName = genre.Name,
            ByGenreName = await _movies.GetByGenreNameAsync(genre.Name),
            AllSorted = await _movies.GetAllSortedAsync(),
            ByGenreId = await _movies.GetByGenreIdAsync(genre.Id),
            Available = await _movies.GetAvailableByGenreAsync(genre.Id, "name", page: 1, pageSize: 2),
            Sql = _movies.GetPaginationSql(genre.Id, page: 1, pageSize: 2),
            MovieList = await _movies.GetMovieListAsync(),
            CountByGenre = counts,
            Search = await _movies.SearchAsync("IN", null, onlyAvailable: true),
            CanDeleteGenre = await _genres.CanDeleteGenreAsync(genre.Id),
            CustomerName = customer?.Name,
            LastRentals = customer is null ? [] : await _rentals.GetLastRentalsAsync(customer.Id, 3),
            MostRented = await _rentals.GetMostRentedMoviesAsync(5),
            NeverRented = await _rentals.GetNeverRentedMoviesAsync(),
            AverageRentals = await _rentals.GetAverageRentalsPerCustomerAsync()
        });
    }
}
