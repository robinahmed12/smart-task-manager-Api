using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Repositories.Interfaces;

namespace TaskManagerApi.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(AppDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id) => await DbSet.FindAsync(id);

        public virtual async Task<IReadOnlyList<T>> GetAllAsync() => await DbSet.ToListAsync();

        public virtual async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await DbSet.Where(predicate).ToListAsync();

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) =>
            await DbSet.AnyAsync(predicate);

        public virtual async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

        public virtual void Update(T entity) => DbSet.Update(entity);

        public virtual void Remove(T entity) => DbSet.Remove(entity);
    }
}
