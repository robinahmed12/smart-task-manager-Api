using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Models;

namespace TaskManagerApi.Dtos
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatusEnum Status { get; set; }

        public DateTime? DueDate { get; set; }

        public int? CategoryId { get; set; }
    }

    /// <summary>Used for the PATCH endpoint to update only the status of a task.</summary>
    public class UpdateTaskStatusDto
    {
        [Required]
        public TaskStatusEnum Status { get; set; }
    }
}
