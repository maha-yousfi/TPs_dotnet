using Microsoft.EntityFrameworkCore;

namespace MovieRental.Data;

// Développement uniquement : applique les migrations des trois contextes.
// Les données de départ sont dans les migrations (HasData).
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<RentalDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Database.MigrateAsync();
    }
}
