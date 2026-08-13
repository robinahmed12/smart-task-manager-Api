using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Dtos;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories.Interfaces;

namespace TaskManagerApi.Repositories
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<TaskItem?> GetByIdWithCategoryAsync(int id) =>
            await DbSet.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetFilteredAsync(TaskQueryParameters query)
        {
            var tasksQuery = DbSet.Include(t => t.Category).AsQueryable();

            if (query.Status.HasValue)
                tasksQuery = tasksQuery.Where(t => t.Status == query.Status.Value);

            if (query.Priority.HasValue)
                tasksQuery = tasksQuery.Where(t => t.Priority == query.Priority.Value);

            if (query.CategoryId.HasValue)
                tasksQuery = tasksQuery.Where(t => t.CategoryId == query.CategoryId.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                tasksQuery = tasksQuery.Where(t =>
                    EF.Functions.Like(t.Title, $"%{term}%") ||
                    (t.Description != null && EF.Functions.Like(t.Description, $"%{term}%")));
            }

            if (query.DueBefore.HasValue)
                tasksQuery = tasksQuery.Where(t => t.DueDate != null && t.DueDate <= query.DueBefore.Value);

            if (query.DueAfter.HasValue)
                tasksQuery = tasksQuery.Where(t => t.DueDate != null && t.DueDate >= query.DueAfter.Value);

            if (query.Overdue == true)
            {
                var now = DateTime.UtcNow;
                tasksQuery = tasksQuery.Where(t =>
                    t.DueDate != null && t.DueDate < now && t.Status != TaskStatusEnum.Completed);
            }

            tasksQuery = ApplySorting(tasksQuery, query.SortBy, query.SortDirection);

            var totalCount = await tasksQuery.CountAsync();

            var items = await tasksQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        private static IQueryable<TaskItem> ApplySorting(IQueryable<TaskItem> source, string? sortBy, string? direction)
        {
            var descending = string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase);

            Func<IQueryable<TaskItem>, IOrderedQueryable<TaskItem>> orderFunc = (sortBy?.ToLowerInvariant()) switch
            {
                "title" => q => descending ? q.OrderByDescending(t => t.Title) : q.OrderBy(t => t.Title),
                "duedate" => q => descending ? q.OrderByDescending(t => t.DueDate) : q.OrderBy(t => t.DueDate),
                "priority" => q => descending ? q.OrderByDescending(t => t.Priority) : q.OrderBy(t => t.Priority),
                "status" => q => descending ? q.OrderByDescending(t => t.Status) : q.OrderBy(t => t.Status),
                _ => q => descending ? q.OrderByDescending(t => t.CreatedAt) : q.OrderBy(t => t.CreatedAt),
            };

            return orderFunc(source);
        }
    }
}
