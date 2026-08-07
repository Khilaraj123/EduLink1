using AutoMapper;
using EduLink.Application.DTOs.Classroom;
using EduLink.Domain.Classrooms.Aggregates;

namespace EduLink.Application.Mappings;

public sealed class ClassroomMappingProfile : Profile
{
    public ClassroomMappingProfile()
    {
        // Aggregate -> DTO only
        CreateMap<Classroom, ClassroomDto>()
            .ForMember(dest => dest.MemberCount, opt => opt.Ignore()) // populated separately
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));
    }
}