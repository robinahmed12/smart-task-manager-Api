using TaskManagerApi.Data;
using TaskManagerApi.Repositories.Interfaces;

namespace TaskManagerApi.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private ITaskRepository? _tasks;
        private ICategoryRepository? _categories;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public ITaskRepository Tasks => _tasks ??= new TaskRepository(_context);

        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
