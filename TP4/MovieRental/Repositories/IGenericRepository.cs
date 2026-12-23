using System.Linq.Expressions;

namespace MovieRental.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(object id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);

    // Lecture sans suivi : les requêtes métier sont composées dans les services.
    IQueryable<T> Query();

    // Appelé par le service, qui seul sait quand l'opération est complète.
    Task SaveChangesAsync();
}
