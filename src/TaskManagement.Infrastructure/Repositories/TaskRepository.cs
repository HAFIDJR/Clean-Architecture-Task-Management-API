using MongoDB.Driver;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Repositories;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IMongoCollection<TaskItem> _tasks;

    public TaskRepository(MongoDbContext context)
    {
        _tasks = context.Tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _tasks.Find(t => t.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _tasks.Find(_ => true).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(Domain.Enums.TaskItemStatus status, CancellationToken cancellationToken = default)
    {
        return await _tasks.Find(t => t.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByAssignedToAsync(string assignedTo, CancellationToken cancellationToken = default)
    {
        return await _tasks.Find(t => t.AssignedTo == assignedTo).ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> CreateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await _tasks.InsertOneAsync(task, cancellationToken: cancellationToken);
        return task;
    }

    public async Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        var result = await _tasks.ReplaceOneAsync(
            t => t.Id == task.Id,
            task,
            cancellationToken: cancellationToken
        );
        
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var result = await _tasks.DeleteOneAsync(t => t.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }

    public async Task<long> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _tasks.CountDocumentsAsync(_ => true, cancellationToken: cancellationToken);
    }
}