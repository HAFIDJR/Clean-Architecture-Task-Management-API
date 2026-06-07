using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Repositories;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskItemDto>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public CreateTaskCommandHandler(ITaskRepository repository , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper ;
    }

    public async Task<TaskItemDto> Handle (CreateTaskCommand request , CancellationToken cancellationToken)
    {
        var task = _mapper.Map<TaskItem>(request.TaskDto);
        var createdTask = await _repository.CreateAsync(task,cancellationToken);
        return _mapper.Map<TaskItemDto>(createdTask);
    }
}