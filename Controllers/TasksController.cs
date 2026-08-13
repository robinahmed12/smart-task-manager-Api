using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Common;
using TaskManagerApi.Dtos;
using TaskManagerApi.Services.Interfaces;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>Get tasks with optional filtering, searching, sorting and pagination.</summary>
        /// <remarks>
        /// Example: GET /api/tasks?status=Pending&amp;priority=High&amp;sortBy=duedate&amp;sortDirection=asc&amp;pageNumber=1&amp;pageSize=10
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<TaskResponseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<PagedResult<TaskResponseDto>>>> GetTasks(
            [FromQuery] TaskQueryParameters query)
        {
            var result = await _taskService.GetTasksAsync(query);
            return Ok(ApiResponse<PagedResult<TaskResponseDto>>.SuccessResponse(result));
        }

        /// <summary>Get a single task by id.</summary>
        [HttpGet("{id:int}", Name = "GetTaskById")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> GetTaskById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(task));
        }

        /// <summary>Create a new task.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> CreateTask([FromBody] CreateTaskDto dto)
        {
            var created = await _taskService.CreateTaskAsync(dto);
            return CreatedAtRoute("GetTaskById", new { id = created.Id },
                ApiResponse<TaskResponseDto>.SuccessResponse(created, "Task created successfully."));
        }

        /// <summary>Fully update an existing task.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            var updated = await _taskService.UpdateTaskAsync(id, dto);
            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(updated, "Task updated successfully."));
        }

        /// <summary>Update only the status of a task (e.g. mark as Completed).</summary>
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<TaskResponseDto>>> UpdateTaskStatus(
            int id, [FromBody] UpdateTaskStatusDto dto)
        {
            var updated = await _taskService.UpdateTaskStatusAsync(id, dto);
            return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(updated, "Task status updated."));
        }

        /// <summary>Delete a task.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }
    }
}
