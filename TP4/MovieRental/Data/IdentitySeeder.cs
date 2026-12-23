using Microsoft.AspNetCore.Identity;
using MovieRental.Models;

namespace MovieRental.Data;

// Au démarrage : crée les rôles et le compte administrateur s'ils n'existent pas.
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppIdentityDbContext>>();

        foreach (var role in new[] { Roles.Admin, Roles.Customer })
            if (!await roleManager.RoleExistsAsync(role))
                Check(await roleManager.CreateAsync(new IdentityRole(role)));

        // Le mot de passe vient des User Secrets ou de la variable d'environnement Admin__Password.
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning("Admin:Password n'est pas défini : aucun compte administrateur n'est créé.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email, City = "Tunis" };
            Check(await userManager.CreateAsync(admin, password));
        }
        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
            Check(await userManager.AddToRoleAsync(admin, Roles.Admin));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
