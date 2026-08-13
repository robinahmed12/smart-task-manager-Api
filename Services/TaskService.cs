using TaskManagerApi.Common;
using TaskManagerApi.Dtos;
using TaskManagerApi.Models;
using TaskManagerApi.Repositories.Interfaces;
using TaskManagerApi.Services.Interfaces;

namespace TaskManagerApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TaskService> _logger;

        public TaskService(IUnitOfWork unitOfWork, ILogger<TaskService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<TaskResponseDto>> GetTasksAsync(TaskQueryParameters query)
        {
            var (items, totalCount) = await _unitOfWork.Tasks.GetFilteredAsync(query);

            return new PagedResult<TaskResponseDto>
            {
                Items = items.Select(MapToDto).ToList(),
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<TaskResponseDto> GetTaskByIdAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithCategoryAsync(id)
                ?? throw new NotFoundException(nameof(TaskItem), id);

            return MapToDto(task);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
        {
            await ValidateCategoryAsync(dto.CategoryId);

            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim(),
                Priority = dto.Priority,
                Status = dto.Status,
                DueDate = dto.DueDate,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow
            };

            if (task.Status == TaskStatusEnum.Completed)
                task.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task {TaskId} created", task.Id);

            var created = await _unitOfWork.Tasks.GetByIdWithCategoryAsync(task.Id);
            return MapToDto(created!);
        }

        public async Task<TaskResponseDto> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(TaskItem), id);

            await ValidateCategoryAsync(dto.CategoryId);

            var wasCompleted = task.Status == TaskStatusEnum.Completed;

            task.Title = dto.Title.Trim();
            task.Description = dto.Description?.Trim();
            task.Priority = dto.Priority;
            task.Status = dto.Status;
            task.DueDate = dto.DueDate;
            task.CategoryId = dto.CategoryId;
            task.UpdatedAt = DateTime.UtcNow;

            if (!wasCompleted && dto.Status == TaskStatusEnum.Completed)
                task.CompletedAt = DateTime.UtcNow;
            else if (dto.Status != TaskStatusEnum.Completed)
                task.CompletedAt = null;

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Tasks.GetByIdWithCategoryAsync(id);
            return MapToDto(updated!);
        }

        public async Task<TaskResponseDto> UpdateTaskStatusAsync(int id, UpdateTaskStatusDto dto)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(TaskItem), id);

            task.Status = dto.Status;
            task.UpdatedAt = DateTime.UtcNow;
            task.CompletedAt = dto.Status == TaskStatusEnum.Completed ? DateTime.UtcNow : null;

            _unitOfWork.Tasks.Update(task);
            await _unitOfWork.SaveChangesAsync();

            var updated = await _unitOfWork.Tasks.GetByIdWithCategoryAsync(id);
            return MapToDto(updated!);
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(TaskItem), id);

            _unitOfWork.Tasks.Remove(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task {TaskId} deleted", id);
        }

        private async Task ValidateCategoryAsync(int? categoryId)
        {
            if (categoryId.HasValue && !await _unitOfWork.Categories.ExistsAsync(c => c.Id == categoryId.Value))
                throw new ValidationAppException($"Category with id '{categoryId}' does not exist.");
        }

        private static TaskResponseDto MapToDto(TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            IsOverdue = task.DueDate.HasValue
                        && task.DueDate.Value < DateTime.UtcNow
                        && task.Status != TaskStatusEnum.Completed,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            CompletedAt = task.CompletedAt,
            CategoryId = task.CategoryId,
            CategoryName = task.Category?.Name
        };
    }
}
