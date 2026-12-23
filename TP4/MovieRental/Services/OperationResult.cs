namespace MovieRental.Services;

// Résultat d'une opération métier. Error est null en cas de succès.
public record OperationResult(string? Error = null)
{
    public bool Success => Error is null;
}
