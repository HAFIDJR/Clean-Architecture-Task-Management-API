using AutoMapper;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile() {
        CreateMap<TaskItem , TaskItemDto>().ReverseMap();
        CreateMap<CreateTaskDto , TaskItem>();
        CreateMap<UpdateTaskDto , TaskItem>();
    }
}