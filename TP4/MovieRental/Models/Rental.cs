using System.ComponentModel.DataAnnotations;

namespace MovieRental.Models;

public class Rental
{
    public int Id { get; set; }

    // Le film est dans une autre base : simple identifiant, pas de clé étrangère possible.
    public int MovieId { get; set; }

    // Le client est dans la même base : vraie relation.
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime RentedAt { get; set; }

    // null tant que le film n'est pas rendu. La location reste dans l'historique.
    // ConcurrencyCheck : deux demandes de retour simultanées ne sont pas acceptées toutes les deux.
    [ConcurrencyCheck]
    public DateTime? ReturnedAt { get; set; }
}
