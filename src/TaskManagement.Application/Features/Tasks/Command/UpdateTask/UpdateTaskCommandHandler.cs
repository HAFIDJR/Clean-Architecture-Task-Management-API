using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Repositories;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskItemDto>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public UpdateTaskCommandHandler(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task <TaskItemDto> Handle(UpdateTaskCommand request , CancellationToken cancellationToken)
    {
        var existingTask = await _repository.GetByIdAsync(request.Id ,cancellationToken);

        if(existingTask == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        _mapper.Map(request.TaskDto , existingTask);
        existingTask.UpdatedAt = DateTime.UtcNow;

        if(request.TaskDto.Status == Domain.Enums.TaskItemStatus.Completed)
        {
            existingTask.MarkAsCompleted();
        }

        await _repository.UpdateAsync(existingTask,cancellationToken);
        return _mapper.Map<TaskItemDto>(existingTask);
    }
}