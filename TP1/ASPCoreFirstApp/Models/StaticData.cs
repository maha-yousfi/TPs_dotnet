namespace ASPCoreFirstApp.Models;

// Données statiques du TP1 (la base de données arrive au TP2).
public static class StaticData
{
    public static readonly List<Movie> Movies =
    [
        new Movie { Id = 1, Name = "Inception" },
        new Movie { Id = 2, Name = "The Matrix" },
        new Movie { Id = 3, Name = "Interstellar" },
        new Movie { Id = 4, Name = "Blade Runner 2049" }
    ];

    public static readonly List<Customer> Customers =
    [
        new Customer { Id = 1, Name = "Ahmed" },
        new Customer { Id = 2, Name = "Sarra" },
        new Customer { Id = 3, Name = "Youssef" }
    ];

    // Id du film -> Ids des clients qui l'ont réservé.
    public static readonly Dictionary<int, int[]> Reservations = new()
    {
        [1] = [1, 2],
        [2] = [3],
        [3] = [1, 2, 3]
    };
}
