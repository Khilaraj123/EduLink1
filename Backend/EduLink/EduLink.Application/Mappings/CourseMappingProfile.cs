using AutoMapper;
using EduLink.Application.DTOs.Course;
using EduLink.Domain.Enrollments.Aggregates;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Application.Mappings;

public sealed class CourseMappingProfile : Profile
{
    public CourseMappingProfile()
    {
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Price.Currency))
            .ForMember(dest => dest.Tags, opt => opt.Ignore());  

        CreateMap<Course, CourseDetailDto>()
            .IncludeBase<Course, CourseDto>()
            .ForMember(dest => dest.Sections, opt => opt.MapFrom(src => src.Sections))
            .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : 0.0))
            .ForMember(dest => dest.EnrollmentCount, opt => opt.Ignore()); 

        CreateMap<Section, SectionDto>()
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons));

        CreateMap<Lesson, LessonDto>();

        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.CourseCount, opt => opt.Ignore());

        CreateMap<Review, ReviewDto>()
            .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment ?? string.Empty));

        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.ProgressPercentage, opt => opt.MapFrom(src => src.ProgressPercent));
    }
}