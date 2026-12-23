using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

// Travaille sur deux bases. Il n'y a pas de transaction commune : chaque SaveChanges
// est atomique dans sa base, mais pas l'ensemble des deux.
public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Customer> _customers;
    private readonly ILogger<RentalService> _logger;

    public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals,
        IGenericRepository<Customer> customers, ILogger<RentalService> logger)
    {
        _movies = movies;
        _rentals = rentals;
        _customers = customers;
        _logger = logger;
    }

    public async Task<OperationResult> RentAsync(int movieId, int customerId)
    {
        var movie = await _movies.GetByIdAsync(movieId);
        if (movie is null) return new OperationResult("Film introuvable.");
        if (!movie.IsAvailable) return new OperationResult("Ce film est déjà loué.");

        // 1. Réserver le film. RowVersion détecte une location faite depuis la lecture.
        movie.IsAvailable = false;
        try
        {
            await _movies.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new OperationResult("Ce film vient d'être loué par quelqu'un d'autre.");
        }

        // 2. Enregistrer la location. En cas d'échec, on annule l'étape 1 (compensation).
        try
        {
            await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rentals.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Location du film {MovieId} annulée", movieId);
            await _movies.MakeAvailableAsync(movieId);
            return new OperationResult("La location n'a pas pu être enregistrée. Réessayez.");
        }

        return new OperationResult();
    }

    // La location est gardée dans l'historique, avec sa date de retour.
    public async Task<OperationResult> ReturnAsync(int rentalId, int customerId)
    {
        var rental = await _rentals.GetByIdAsync(rentalId);
        if (rental is null || rental.CustomerId != customerId) return new OperationResult("Location introuvable.");
        if (rental.ReturnedAt is not null) return new OperationResult("Ce film a déjà été rendu.");

        rental.ReturnedAt = DateTime.UtcNow;
        try
        {
            await _rentals.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new OperationResult("Ce film a déjà été rendu.");
        }
        await _movies.MakeAvailableAsync(rental.MovieId);
        return new OperationResult();
    }

    public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
        => await WithTitlesAsync(await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync());

    // Contrôle de propriété : le filtre sur CustomerId empêche de lire la location d'un autre client.
    public async Task<RentalHistoryVm?> GetRentalAsync(int rentalId, int customerId)
        => (await WithTitlesAsync(await _rentals.FindAsync(r => r.Id == rentalId && r.CustomerId == customerId)))
            .FirstOrDefault();

    // 9. Les n dernières locations d'un client
    public async Task<List<RentalHistoryVm>> GetLastRentalsAsync(int customerId, int n)
        => await WithTitlesAsync(await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync());

    // 10. Films les plus loués : comptage dans une base, titres dans l'autre
    public async Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top)
    {
        var counts = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .ThenBy(g => g.MovieId)
            .Take(top)
            .ToListAsync();

        var titles = await GetTitlesAsync(counts.Select(c => c.MovieId));
        return counts.Select(c => new MovieRentalCountVm(TitleOf(titles, c.MovieId), c.Count)).ToList();
    }

    // 11. Films jamais loués : les identifiants loués deviennent un NOT IN
    public async Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        return await _movies.Query()
            .Where(m => !rentedIds.Contains(m.Id))
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm
            {
                Id = m.Id,
                Name = m.Name,
                GenreName = m.Genre!.Name,
                IsAvailable = m.IsAvailable
            })
            .ToListAsync();
    }

    // 12. Moyenne par client, y compris les clients sans location. (double?) : pas d'erreur si la table est vide.
    public async Task<double> GetAverageRentalsPerCustomerAsync()
        => await _customers.Query().Select(c => (double?)c.Rentals.Count()).AverageAsync() ?? 0;

    // Une seule requête pour tous les titres, au lieu d'une par location (N+1).
    private async Task<List<RentalHistoryVm>> WithTitlesAsync(List<Rental> rentals)
    {
        var titles = await GetTitlesAsync(rentals.Select(r => r.MovieId));
        return rentals
            .Select(r => new RentalHistoryVm(r.Id, TitleOf(titles, r.MovieId), r.RentedAt, r.ReturnedAt))
            .ToList();
    }

    private Task<Dictionary<int, string>> GetTitlesAsync(IEnumerable<int> movieIds)
    {
        var ids = movieIds.Distinct().ToList();
        return _movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);
    }

    private static string TitleOf(Dictionary<int, string> titles, int movieId)
        => titles.GetValueOrDefault(movieId, "(film supprimé)");
}
