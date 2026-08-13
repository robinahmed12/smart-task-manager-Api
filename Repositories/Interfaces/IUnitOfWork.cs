namespace TaskManagerApi.Repositories.Interfaces
{
    /// <summary>
    /// Coordinates repositories that share a single DbContext / transaction and
    /// exposes a single SaveChangesAsync so services don't talk to EF Core directly.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        ITaskRepository Tasks { get; }
        ICategoryRepository Categories { get; }

        Task<int> SaveChangesAsync();
    }
}
