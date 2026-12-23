namespace ASPCoreFirstApp.Models;

public class Rental
{
    public int Id { get; set; }

    // Le film est dans une autre base : simple identifiant, pas de clé étrangère possible.
    public int MovieId { get; set; }

    // Le client est dans la même base : vraie relation.
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime RentedAt { get; set; }
}
