using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Course;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Application.Interfaces.External;
using EduLink.Domain.Common;
using EduLink.Domain.Enrollments.Aggregates;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICertificateGeneratorQueue _certificateGeneratorQueue;

    public EnrollmentService(
        IEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICertificateGeneratorQueue certificateGeneratorQueue)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _certificateGeneratorQueue = certificateGeneratorQueue;
    }

    public async Task<EnrollmentDto> GetByIdAsync(
        Guid enrollmentId,
        CancellationToken cancellationToken = default)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId, cancellationToken)
            ?? throw new NotFoundException($"Enrollment {enrollmentId} not found.");

        return _mapper.Map<EnrollmentDto>(enrollment);
    }

    public async Task<IReadOnlyCollection<EnrollmentDto>> GetByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var enrollments = await _enrollmentRepository.GetByStudentIdAsync(
            studentId,
            cancellationToken);

        return _mapper.Map<IReadOnlyCollection<EnrollmentDto>>(enrollments);
    }

    public async Task<IReadOnlyCollection<EnrollmentDto>> GetByCourseIdAsync(
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        var enrollments = await _enrollmentRepository.GetByCourseIdAsync(
            courseId,
            cancellationToken);

        return _mapper.Map<IReadOnlyCollection<EnrollmentDto>>(enrollments);
    }

    public async Task<EnrollmentDto> EnrollAsync(
        CreateEnrollmentDto request,
        CancellationToken cancellationToken = default)
    {
        var studentId = _currentUserService.GetUserId();

        // Verify course exists
        var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken)
            ?? throw new NotFoundException($"Course {request.CourseId} not found.");

        if (course.Status != Domain.SharedKernel.Enums.CourseStatus.Published)
            throw new DomainException("Cannot enroll in an unpublished course.");

        // Check if already enrolled
        var existingEnrollment = await _enrollmentRepository.GetByStudentAndCourseAsync(
            studentId,
            request.CourseId,
            cancellationToken);

        if (existingEnrollment.Count > 0)
            throw new DomainException("You are already enrolled in this course.");

        // Create enrollment (payment ID is optional for free courses)
        var enrollment = new Enrollment(
            studentId: studentId,
            courseId: request.CourseId,
            paymentId: request.PaymentId == Guid.Empty ? null : request.PaymentId);

        await _enrollmentRepository.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<EnrollmentDto>(enrollment);
    }

    public async Task UpdateProgressAsync(
        Guid enrollmentId,
        decimal progressPercent,
        CancellationToken cancellationToken = default)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId, cancellationToken)
            ?? throw new NotFoundException($"Enrollment {enrollmentId} not found.");

        var currentUserId = _currentUserService.GetUserId();

        // Allow only the student or system to update their own progress
        if (enrollment.StudentId != currentUserId)
            throw new DomainException("You can only update your own enrollment progress.");

        enrollment.UpdateProgress(progressPercent);

        _enrollmentRepository.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (enrollment.IsCompleted)
        {
            _certificateGeneratorQueue.QueueCertificateGeneration(enrollment.StudentId, enrollment.CourseId);
        }
    }
}