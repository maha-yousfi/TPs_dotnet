using MovieRental.Models;

namespace MovieRental.ViewModels;

public class MovieIndexViewModel
{
    public required List<MovieListItemVm> Movies { get; init; }
    public string? Keyword { get; init; }
    public Guid? GenreId { get; init; }
    public bool OnlyAvailable { get; init; }
}

public class AvailableMoviesViewModel
{
    public required Genre Genre { get; init; }
    public required PagedResult<MovieListItemVm> Movies { get; init; }
    public required string Sort { get; init; }
}

public class LinqViewModel
{
    public required string GenreName { get; init; }
    public required List<Movie> ByGenreName { get; init; }
    public required List<Movie> AllSorted { get; init; }
    public required List<Movie> ByGenreId { get; init; }
    public required PagedResult<MovieListItemVm> Available { get; init; }
    public required PaginationSql Sql { get; init; }
    public required List<MovieListItemVm> MovieList { get; init; }
    public required List<GenreCountVm> CountByGenre { get; init; }
    public required List<MovieListItemVm> Search { get; init; }
    public required bool CanDeleteGenre { get; init; }
    public string? CustomerName { get; init; }
    public required List<RentalHistoryVm> LastRentals { get; init; }
    public required List<MovieRentalCountVm> MostRented { get; init; }
    public required List<MovieListItemVm> NeverRented { get; init; }
    public required double AverageRentals { get; init; }
}
