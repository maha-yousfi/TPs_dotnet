using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Data;

// Développement uniquement : applique les migrations des deux contextes.
// Les données de départ sont dans les migrations (HasData).
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<RentalDbContext>().Database.MigrateAsync();
    }
}
