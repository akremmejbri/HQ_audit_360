namespace HQAudit.Domain.Interfaces;

/// <summary>
/// Base repository interface for generic CRUD operations
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Get entity by ID
    /// </summary>
    Task<TEntity?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get all entities
    /// </summary>
    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// Add entity
    /// </summary>
    Task AddAsync(TEntity entity);

    /// <summary>
    /// Update entity
    /// </summary>
    Task UpdateAsync(TEntity entity);

    /// <summary>
    /// Delete entity
    /// </summary>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Save changes to the database
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Check if entity exists
    /// </summary>
    Task<bool> ExistsAsync(Guid id);
}

/// <summary>
/// Unit of work pattern interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Save all pending changes
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Begin a new transaction
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commit current transaction
    /// </summary>
    Task CommitAsync();

    /// <summary>
    /// Rollback current transaction
    /// </summary>
    Task RollbackAsync();
}
