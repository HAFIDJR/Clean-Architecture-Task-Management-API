using MediatR;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(string Id, UpdateTaskDto TaskDto) : IRequest<TaskItemDto>;