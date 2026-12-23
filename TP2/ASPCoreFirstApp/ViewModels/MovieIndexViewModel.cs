using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.ViewModels;

public class MovieIndexViewModel
{
    public required List<Movie> Movies { get; init; }
    public required string SortOrder { get; init; }
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public required int TotalPages { get; init; }

    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
