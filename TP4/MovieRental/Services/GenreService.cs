using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IMovieRepository _movies;

    public GenreService(IGenericRepository<Genre> genres, IMovieRepository movies)
    {
        _genres = genres;
        _movies = movies;
    }

    public Task<List<Genre>> GetAllAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();

    public Task<Genre?> GetAsync(Guid id) => _genres.GetByIdAsync(id);

    // 6. Nombre de films par genre. Un GroupBy sur Movies seul oublierait les genres sans film :
    // les effectifs sont donc complétés avec la liste des genres (0 par défaut).
    public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await _movies.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.GenreId, g => g.Count);

        return (await _genres.GetAllAsync())
            .Select(g => new GenreCountVm(g.Id, g.Name, counts.GetValueOrDefault(g.Id)))
            .OrderByDescending(g => g.MovieCount)
            .ThenBy(g => g.Name)
            .ToList();
    }

    // 8. Vrai si aucun film n'a ce genre
    public async Task<bool> CanDeleteGenreAsync(Guid genreId)
        => !await _movies.Query().AnyAsync(m => m.GenreId == genreId);

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _genres.SaveChangesAsync();
    }

    public async Task<OperationResult> UpdateAsync(Guid id, string name)
    {
        var genre = await _genres.GetByIdAsync(id);
        if (genre is null) return new OperationResult("Genre introuvable.");

        genre.Name = name;
        await _genres.SaveChangesAsync();
        return new OperationResult();
    }

    public async Task<OperationResult> DeleteAsync(Guid id)
    {
        const string notEmpty = "Ce genre contient des films, il ne peut pas être supprimé.";
        if (!await CanDeleteGenreAsync(id)) return new OperationResult(notEmpty);

        var genre = await _genres.GetByIdAsync(id);
        if (genre is null) return new OperationResult();

        _genres.Remove(genre);
        try
        {
            await _genres.SaveChangesAsync();
            return new OperationResult();
        }
        catch (DbUpdateException)
        {
            // Un film a été ajouté entre la vérification et la suppression : la clé étrangère bloque.
            return new OperationResult(notEmpty);
        }
    }
}
