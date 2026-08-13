namespace TaskManagerApi.Models
{
    /// <summary>
    /// Named "TaskStatusEnum" (instead of "TaskStatus") to avoid clashing with
    /// System.Threading.Tasks.TaskStatus, which is implicitly in scope.
    /// </summary>
    public enum TaskStatusEnum
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3
    }
}
