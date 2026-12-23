namespace MovieRental.ViewModels;

public class CustomerRowViewModel
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public string? Email { get; init; }
    public required string MembershipName { get; init; }
    public int DiscountPercent { get; init; }
}
