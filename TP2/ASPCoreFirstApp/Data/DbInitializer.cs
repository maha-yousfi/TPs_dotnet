using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Data;

// Développement uniquement : applique les migrations des deux contextes
// et ajoute quelques films pour tester le tri et la pagination.
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var catalog = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var rental = scope.ServiceProvider.GetRequiredService<RentalDbContext>();

        await catalog.Database.MigrateAsync();
        await rental.Database.MigrateAsync();

        if (await catalog.Movies.AnyAsync()) return;

        catalog.Movies.AddRange(
            new Movie { Name = "Inception", GenreId = 1 },
            new Movie { Name = "The Matrix", GenreId = 1 },
            new Movie { Name = "Interstellar", GenreId = 2 },
            new Movie { Name = "Blade Runner 2049", GenreId = 1 },
            new Movie { Name = "Forrest Gump", GenreId = 2 },
            new Movie { Name = "The Mask", GenreId = 3 },
            new Movie { Name = "Whiplash", GenreId = 2 });
        await catalog.SaveChangesAsync();
    }
}
