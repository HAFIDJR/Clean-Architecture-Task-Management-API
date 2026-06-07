using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Repositories;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TaskItem>> GetByStatusAsync(Enums.TaskItemStatus status, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TaskItem>> GetByAssignedToAsync(string assignedTo, CancellationToken cancellationToken = default);
    
    Task<TaskItem> CreateAsync(TaskItem task, CancellationToken cancellationToken = default);
    
    Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
    
    Task<long> CountAsync(CancellationToken cancellationToken = default);
}