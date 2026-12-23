using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Data;

// Contexte de la location (base RentalDb, schéma "rental").
public class RentalDbContext : DbContext
{
    public RentalDbContext(DbContextOptions<RentalDbContext> options)
        : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("rental");

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Ahmed" },
            new Customer { Id = 2, Name = "Sarra" },
            new Customer { Id = 3, Name = "Youssef" });
    }
}
