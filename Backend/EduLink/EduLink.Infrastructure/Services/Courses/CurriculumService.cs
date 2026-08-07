using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Domain.Learning.Aggregates;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class CurriculumService : ICurriculumService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CurriculumService(
        ICourseRepository courseRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SectionDto> AddSectionAsync(
        Guid courseId,
        CreateSectionDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(
            courseId,
            cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");

        var section = course.AddSection(
            request.Title,
            request.OrderIndex);

        _courseRepository.Update(course);
        _courseRepository.MarkSectionAsAdded(section);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<SectionDto>(section);
    }

    public async Task<LessonDto> AddLessonAsync(
        Guid sectionId,
        CreateLessonDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetBySectionIdAsync(
            sectionId,
            cancellationToken);
        if(course is null)
            throw new NotFoundException("Section not found.");

        var section = course.Sections
            .FirstOrDefault(x => x.Id == sectionId)
            ?? throw new NotFoundException("Section not found.");

        var lesson = section.AddLesson(
            request.Title,
            request.Type,
            request.OrderIndex,
            request.DurationInSeconds,
            request.IsFree,
            request.Content,
            request.VideoUrl
            );

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LessonDto>(lesson);
    }

    public async Task<SectionDto> UpdateSectionAsync(
        Guid sectionId,
        UpdateSectionDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetBySectionIdAsync(
            sectionId,
            cancellationToken)
            ?? throw new NotFoundException("Section not found.");

        var section = course.Sections
            .FirstOrDefault(x => x.Id == sectionId)
            ?? throw new NotFoundException("Section not found.");

        section.UpdateTitle(request.Title);
        section.Reorder(request.OrderIndex);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<SectionDto>(section);
    }

    public async Task<LessonDto> UpdateLessonAsync(
        Guid lessonId,
        UpdateLessonDto request,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByLessonIdAsync(
            lessonId,
            cancellationToken);

        if(course is null)
            throw new NotFoundException("Lesson not found.");

        var lesson = course.Sections
            .SelectMany(x => x.Lessons)
            .FirstOrDefault(x => x.Id == lessonId)
            ?? throw new NotFoundException($"Lesson {lessonId} not found.");

        lesson.UpdateDetails(request.Title, request.DurationInSeconds, request.IsFree);
        lesson.UpdateContent(request.Content, request.VideoUrl);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<LessonDto>(lesson);
    }

    public async Task DeleteSectionAsync(
        Guid sectionId,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetBySectionIdAsync(
            sectionId,
            cancellationToken)
            ?? throw new NotFoundException("Section not found.");

        course.RemoveSection(sectionId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByLessonIdAsync(
            lessonId,
            cancellationToken)
            ?? throw new NotFoundException("Lesson not found.");

        var section = course.Sections.FirstOrDefault(s => s.Lessons.Any(l => l.Id == lessonId))
            ?? throw new NotFoundException($"Lesson {lessonId} not found in any section.");

        section.RemoveLesson(lessonId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SectionDto>> GetSectionsAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(
            courseId,
            cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");

        return _mapper.Map<IReadOnlyCollection<SectionDto>>(
            course.Sections.OrderBy(x => x.OrderIndex));
    }
}