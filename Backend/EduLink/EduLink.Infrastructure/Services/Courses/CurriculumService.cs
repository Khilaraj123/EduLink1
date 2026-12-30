using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Domain.Learning.Aggregates;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class CurriculumService : ICurriculumService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CurriculumService> _logger;

    public CurriculumService(
        ICourseRepository courseRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CurriculumService> logger)
    {
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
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

        _logger.LogInformation("Section '{Title}' added with ID {SectionId} to course {CourseId}",
            section.Title, section.Id, courseId);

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

        _courseRepository.MarkLessonAsAdded(lesson);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Lesson '{Title}' ({Type}) added with ID {LessonId} to section {SectionId} (course {CourseId})",
            lesson.Title, lesson.Type, lesson.Id, sectionId, course.Id);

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

        _logger.LogInformation("Section {SectionId} in course {CourseId} updated",
            sectionId, course.Id);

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

        _logger.LogInformation("Lesson {LessonId} in course {CourseId} updated",
            lessonId, course.Id);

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

        _logger.LogInformation("Section {SectionId} deleted from course {CourseId}",
            sectionId, course.Id);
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

        _logger.LogInformation("Lesson {LessonId} deleted from section {SectionId} (course {CourseId})",
            lessonId, section.Id, course.Id);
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