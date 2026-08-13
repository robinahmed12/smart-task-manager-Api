using TaskManagerApi.Models;

namespace TaskManagerApi.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetByIdWithTasksAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
    }
}
