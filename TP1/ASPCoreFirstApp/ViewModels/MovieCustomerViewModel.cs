using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.ViewModels;

public class MovieCustomerViewModel
{
    public required Movie Movie { get; set; }
    public List<Customer> Customers { get; set; } = [];
}
