using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories.Interfaces;

namespace TaskManagerApi.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Category?> GetByIdWithTasksAsync(int id) =>
            await DbSet.Include(c => c.Tasks).FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            var query = DbSet.Where(c => c.Name.ToLower() == name.ToLower());
            if (excludeId.HasValue)
                query = query.Where(c => c.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}
