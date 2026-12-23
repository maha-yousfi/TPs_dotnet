using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Repositories;

public class MovieRepository : GenericRepository<Movie, CatalogDbContext>, IMovieRepository
{
    public MovieRepository(CatalogDbContext context) : base(context) { }

    public Task<List<Movie>> GetByGenreAsync(Guid genreId)
        => Query().Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync();

    public Task<List<Movie>> GetAvailableAsync()
        => Query().Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync();

    public Task<Movie?> GetWithGenreAsync(int id)
        => Query().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

    public Task MakeAvailableAsync(int id)
        => Set.Where(m => m.Id == id).ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, true));
}
