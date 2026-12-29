using AutoMapper;
using EduLink.Application.DTOs.Assignment;
using EduLink.Domain.Assessments.Aggregates;

namespace EduLink.Application.Mappings;

public sealed class AssignmentMappingProfile : Profile
{
    public AssignmentMappingProfile()
    {
        // Aggregate -> DTO only
        CreateMap<Assignment, AssignmentDto>()
            .ForMember(dest => dest.Attachments, opt => opt.Ignore()); 

        CreateMap<Submission, SubmissionDto>()
            .ForMember(dest => dest.TextContent, opt => opt.MapFrom(src => src.Content))
            .ForMember(dest => dest.Attachments, opt => opt.Ignore());
    }
}