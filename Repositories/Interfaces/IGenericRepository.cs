using System.Linq.Expressions;

namespace TaskManagerApi.Repositories.Interfaces
{
    /// <summary>
    /// Generic repository abstraction over EF Core for basic CRUD operations,
    /// shared by every entity-specific repository (Repository Pattern).
    /// </summary>
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}
