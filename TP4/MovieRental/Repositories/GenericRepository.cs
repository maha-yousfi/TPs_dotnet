using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Repositories;

// TContext indique à l'injection de dépendances lequel des contextes utiliser.
// Les services ne le voient pas : ils dépendent seulement de IGenericRepository<T>.
public class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : class
    where TContext : DbContext
{
    private readonly TContext _context;
    protected DbSet<T> Set { get; }

    public GenericRepository(TContext context)
    {
        _context = context;
        Set = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(object id) => await Set.FindAsync(id);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => Set.AsNoTracking().Where(predicate).ToListAsync();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public IQueryable<T> Query() => Set.AsNoTracking();

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
