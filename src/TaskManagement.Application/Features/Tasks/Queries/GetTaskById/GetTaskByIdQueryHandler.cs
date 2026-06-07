using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Repositories;

namespace TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskItemDto>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public GetTaskByIdQueryHandler(ITaskRepository repository , IMapper mapper)
    {
         _repository = repository;
        _mapper = mapper;
    }

    public async Task<TaskItemDto> Handle(GetTaskByIdQuery request , CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id , cancellationToken);

        if (task == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        return _mapper.Map<TaskItemDto>(task);
    }
}