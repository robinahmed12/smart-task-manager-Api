using TaskManagerApi.Dtos;
using TaskManagerApi.Models;

namespace TaskManagerApi.Repositories.Interfaces
{
    public interface ITaskRepository : IGenericRepository<TaskItem>
    {
        /// <summary>
        /// Returns tasks matching the given filter/search/sort criteria along with
        /// the total count (before pagination) so the service layer can build a PagedResult.
        /// </summary>
        Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetFilteredAsync(TaskQueryParameters query);

        /// <summary>Eagerly loads the Category navigation property.</summary>
        Task<TaskItem?> GetByIdWithCategoryAsync(int id);
    }
}
