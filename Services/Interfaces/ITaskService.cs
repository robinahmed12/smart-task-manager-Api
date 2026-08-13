using TaskManagerApi.Common;
using TaskManagerApi.Dtos;

namespace TaskManagerApi.Services.Interfaces
{
    public interface ITaskService
    {
        Task<PagedResult<TaskResponseDto>> GetTasksAsync(TaskQueryParameters query);
        Task<TaskResponseDto> GetTaskByIdAsync(int id);
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto);
        Task<TaskResponseDto> UpdateTaskAsync(int id, UpdateTaskDto dto);
        Task<TaskResponseDto> UpdateTaskStatusAsync(int id, UpdateTaskStatusDto dto);
        Task DeleteTaskAsync(int id);
    }
}
