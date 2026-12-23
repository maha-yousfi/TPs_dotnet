namespace ASPCoreFirstApp.ViewModels;

public class RentalRowViewModel
{
    public int Id { get; init; }
    public required string MovieName { get; init; }
    public required string CustomerName { get; init; }
    public DateTime RentedAt { get; init; }
}
