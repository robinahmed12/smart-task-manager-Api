using TaskManagerApi.Models;

namespace TaskManagerApi.Dtos
{
    public class TaskQueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;

        public int PageNumber { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 1 : value);
        }

        /// <summary>Filter by status, e.g. "Pending", "InProgress", "Completed", "Cancelled".</summary>
        public TaskStatusEnum? Status { get; set; }

        /// <summary>Filter by priority, e.g. "Low", "Medium", "High", "Urgent".</summary>
        public TaskPriority? Priority { get; set; }

        public int? CategoryId { get; set; }

        /// <summary>Free-text search across Title and Description.</summary>
        public string? Search { get; set; }

        /// <summary>Only tasks due before this date.</summary>
        public DateTime? DueBefore { get; set; }

        /// <summary>Only tasks due after this date.</summary>
        public DateTime? DueAfter { get; set; }

        /// <summary>Only tasks that are overdue (DueDate in the past and not completed).</summary>
        public bool? Overdue { get; set; }

        /// <summary>Field to sort by: title, duedate, priority, status, createdat (default createdat).</summary>
        public string? SortBy { get; set; } = "createdat";

        /// <summary>Sort direction: asc or desc (default desc).</summary>
        public string? SortDirection { get; set; } = "desc";
    }
}
