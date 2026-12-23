using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services;

// Error est null en cas de succès.
public record RentalResult(string? Error = null)
{
    public bool Success => Error is null;
}

// Louer un film modifie deux bases. Il n'y a pas de transaction commune : chaque SaveChanges
// est atomique dans sa base, mais pas l'ensemble des deux.
public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;
    private readonly ILogger<RentalService> _logger;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental, ILogger<RentalService> logger)
    {
        _catalog = catalog;
        _rental = rental;
        _logger = logger;
    }

    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        if (!await _rental.Customers.AnyAsync(c => c.Id == customerId))
            return new RentalResult("Client introuvable.");

        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie is null) return new RentalResult("Film introuvable.");
        if (!movie.IsAvailable) return new RentalResult("Ce film est déjà loué.");

        // 1. Réserver le film. RowVersion détecte une location faite depuis la lecture.
        movie.IsAvailable = false;
        try
        {
            await _catalog.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new RentalResult("Ce film vient d'être modifié ou loué par quelqu'un d'autre.");
        }

        // 2. Enregistrer la location. En cas d'échec, on annule l'étape 1 (compensation).
        try
        {
            _rental.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rental.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Location du film {MovieId} annulée", movieId);
            await MakeAvailableAsync(movieId);
            return new RentalResult("La location n'a pas pu être enregistrée. Réessayez.");
        }

        return new RentalResult();
    }

    // Retour du film : la location est supprimée et le film redevient disponible.
    public async Task ReturnAsync(int rentalId)
    {
        var rental = await _rental.Rentals.FindAsync(rentalId);
        if (rental is null) return;

        _rental.Rentals.Remove(rental);
        await _rental.SaveChangesAsync();
        await MakeAvailableAsync(rental.MovieId);
    }

    private Task MakeAvailableAsync(int movieId)
        => _catalog.Movies.Where(m => m.Id == movieId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, true));
}
