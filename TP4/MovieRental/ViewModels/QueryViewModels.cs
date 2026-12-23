using MovieRental.Models;

namespace MovieRental.ViewModels;

public class MovieListItemVm
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string GenreName { get; init; }
    public bool IsAvailable { get; init; }
}

public record GenreCountVm(Guid Id, string Name, int MovieCount);

public record MovieRentalCountVm(string Title, int RentalCount);

public record RentalHistoryVm(int Id, string MovieTitle, DateTime RentedAt, DateTime? ReturnedAt);

public record MovieReviewsVm(List<Review> Reviews, double? AverageRating);

public record PaginationSql(string Good, string TooEarly, int RowsReadTooEarly, int PageRows);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalPages)
{
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}

public record UserRowVm(string Email, string City);
