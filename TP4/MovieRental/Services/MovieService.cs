using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
    {
        _movies = movies;
        _genres = genres;
    }

    // 1. Films d'un genre choisi par son nom
    public Task<List<Movie>> GetByGenreNameAsync(string genreName)
        => _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.Genre!.Name == genreName)
            .OrderBy(m => m.Name)
            .ToListAsync();

    // 2. Tous les films, par nom puis par genre
    public Task<List<Movie>> GetAllSortedAsync()
        => _movies.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();

    // 3. Films par GenreId
    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId) => _movies.GetByGenreAsync(genreId);

    // 4. Films disponibles d'un genre, triés et paginés
    public async Task<PagedResult<MovieListItemVm>> GetAvailableByGenreAsync(
        Guid genreId, string sort, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var total = await _movies.Query().CountAsync(m => m.GenreId == genreId && m.IsAvailable);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await AvailableByGenreQuery(genreId, sort, page, pageSize).ToListAsync();
        return new PagedResult<MovieListItemVm>(items, page, pageSize, totalPages);
    }

    private IQueryable<MovieListItemVm> AvailableByGenreQuery(Guid genreId, string sort, int page, int pageSize)
    {
        var movies = _movies.Query().Where(m => m.GenreId == genreId && m.IsAvailable);

        // ThenBy(Id) : ordre stable d'une page à l'autre quand deux noms sont égaux.
        var sorted = sort == "name_desc"
            ? movies.OrderByDescending(m => m.Name).ThenBy(m => m.Id)
            : movies.OrderBy(m => m.Name).ThenBy(m => m.Id);

        return ToListItems(sorted.Skip((page - 1) * pageSize).Take(pageSize));
    }

    public PaginationSql GetPaginationSql(Guid genreId, int page, int pageSize)
    {
        var good = AvailableByGenreQuery(genreId, "name", page, pageSize).ToQueryString();

        // Version volontairement mauvaise : ToList() exécute la requête tout de suite.
        // Le tri et la pagination sont ensuite faits en mémoire, sur toutes les lignes lues.
        var tooEarly = _movies.Query().Where(m => m.GenreId == genreId && m.IsAvailable);
        var loaded = tooEarly.ToList();
        var pageItems = loaded.OrderBy(m => m.Name).Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PaginationSql(good, tooEarly.ToQueryString(), loaded.Count, pageItems.Count);
    }

    // 5. Projection : seules les colonnes utiles sont lues, l'entité n'est pas exposée
    public Task<List<MovieListItemVm>> GetMovieListAsync()
        => ToListItems(_movies.Query().OrderBy(m => m.Name)).ToListAsync();

    // 7. Filtres facultatifs, ajoutés un par un avant l'exécution
    public Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = _movies.Query();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lowered = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(lowered));
        }
        if (genreId is not null)
            query = query.Where(m => m.GenreId == genreId);
        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return ToListItems(query.OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name)).ToListAsync();
    }

    private static IQueryable<MovieListItemVm> ToListItems(IQueryable<Movie> movies)
        => movies.Select(m => new MovieListItemVm
        {
            Id = m.Id,
            Name = m.Name,
            GenreName = m.Genre!.Name,
            IsAvailable = m.IsAvailable
        });

    public Task<Movie?> GetAsync(int id) => _movies.GetWithGenreAsync(id);

    public async Task<OperationResult> CreateAsync(Movie movie)
    {
        if (!await GenreExistsAsync(movie.GenreId)) return new OperationResult("Choisissez un genre.");

        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _movies.SaveChangesAsync();
        return new OperationResult();
    }

    public async Task<OperationResult> UpdateAsync(int id, string name, Guid genreId)
    {
        if (!await GenreExistsAsync(genreId)) return new OperationResult("Choisissez un genre.");

        // Entité suivie : EF n'envoie que les colonnes changées, IsAvailable n'est pas écrasé.
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return new OperationResult("Film introuvable.");

        movie.Name = name;
        movie.GenreId = genreId;
        return await SaveAsync();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return new OperationResult();

        // Les locations sont dans une autre base : aucune clé étrangère ne protège un film loué.
        if (!movie.IsAvailable) return new OperationResult("Ce film est loué, il ne peut pas être supprimé.");

        _movies.Remove(movie);
        return await SaveAsync();
    }

    private async Task<OperationResult> SaveAsync()
    {
        try
        {
            await _movies.SaveChangesAsync();
            return new OperationResult();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new OperationResult("Ce film vient d'être modifié ou loué. Vérifiez puis réessayez.");
        }
    }

    private Task<bool> GenreExistsAsync(Guid genreId) => _genres.Query().AnyAsync(g => g.Id == genreId);
}
