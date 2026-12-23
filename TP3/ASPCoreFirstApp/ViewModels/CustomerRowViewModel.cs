namespace ASPCoreFirstApp.ViewModels;

public class CustomerRowViewModel
{
    public required string Name { get; init; }
    public string? Email { get; init; }
    public required string MembershipName { get; init; }
    public int DiscountPercent { get; init; }
}

public class CustomerIndexViewModel
{
    public required List<CustomerRowViewModel> Customers { get; init; }
    public required bool UseInclude { get; init; }
    public required string Sql { get; init; }
}
