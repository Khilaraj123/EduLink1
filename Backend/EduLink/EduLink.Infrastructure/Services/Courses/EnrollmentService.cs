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
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Courses;

public sealed class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICertificateGeneratorQueue _certificateGeneratorQueue;
    private readonly ILogger<EnrollmentService> _logger;

    public EnrollmentService(
        IEnrollmentRepository enrollmentRepository,
        ICourseRepository courseRepository,
        IPaymentRepository paymentRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICertificateGeneratorQueue certificateGeneratorQueue,
        ILogger<EnrollmentService> logger)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
        _paymentRepository = paymentRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _certificateGeneratorQueue = certificateGeneratorQueue;
        _logger = logger;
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
        {
            _logger.LogWarning(
                "Enrollment rejected: student {StudentId} attempted to enroll in unpublished course {CourseId}",
                studentId, request.CourseId);
            throw new DomainException("Cannot enroll in an unpublished course.");
        }

        // Check if already enrolled
        var existingEnrollment = await _enrollmentRepository.GetByStudentAndCourseAsync(
            studentId,
            request.CourseId,
            cancellationToken);

        if (existingEnrollment.Count > 0)
        {
            _logger.LogWarning(
                "Enrollment rejected: student {StudentId} is already enrolled in course {CourseId}",
                studentId, request.CourseId);
            throw new DomainException("You are already enrolled in this course.");
        }

        Guid? verifiedPaymentId = null;
        if (course.Price.Amount > 0)
        {
            if (request.PaymentId == Guid.Empty)
            {
                _logger.LogWarning(
                    "Enrollment rejected: missing payment for paid course {CourseId} by student {StudentId}",
                    request.CourseId, studentId);
                throw new DomainException("A completed payment is required to enroll in this paid course.");
            }

            var payment = await _paymentRepository.GetByIdAsync(request.PaymentId, cancellationToken)
                ?? throw new DomainException("Payment record not found.");

            if (payment.UserId != studentId || payment.CourseId != request.CourseId)
            {
                _logger.LogWarning(
                    "Enrollment rejected: payment {PaymentId} does not match student {StudentId} or course {CourseId}",
                    payment.Id, studentId, request.CourseId);
                throw new DomainException("Payment does not match the student or course.");
            }

            if (payment.Status != Domain.SharedKernel.Enums.PaymentStatus.Completed)
            {
                _logger.LogWarning(
                    "Enrollment rejected: payment {PaymentId} status is {Status} for student {StudentId} and course {CourseId}",
                    payment.Id, payment.Status, studentId, request.CourseId);
                throw new DomainException("Payment has not been completed.");
            }

            verifiedPaymentId = payment.Id;
        }
        else if (request.PaymentId != Guid.Empty)
        {
            verifiedPaymentId = request.PaymentId;
        }

        // Create enrollment (payment ID is optional for free courses)
        var enrollment = new Enrollment(
            studentId: studentId,
            courseId: request.CourseId,
            paymentId: verifiedPaymentId);

        await _enrollmentRepository.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Student {StudentId} enrolled in course {CourseId} (enrollment {EnrollmentId}, payment {PaymentId})",
            studentId, request.CourseId, enrollment.Id, verifiedPaymentId);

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
        {
            _logger.LogWarning(
                "Unauthorized progress update attempt on enrollment {EnrollmentId} by user {UserId} (owner: {OwnerId})",
                enrollmentId, currentUserId, enrollment.StudentId);
            throw new DomainException("You can only update your own enrollment progress.");
        }

        enrollment.UpdateProgress(progressPercent);

        _enrollmentRepository.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Enrollment {EnrollmentId} progress updated to {ProgressPercent}% for student {StudentId} (course {CourseId})",
            enrollmentId, progressPercent, enrollment.StudentId, enrollment.CourseId);

        if (enrollment.IsCompleted)
        {
            _logger.LogInformation(
                "Enrollment {EnrollmentId} completed; queuing certificate generation for student {StudentId}, course {CourseId}",
                enrollmentId, enrollment.StudentId, enrollment.CourseId);
            _certificateGeneratorQueue.QueueCertificateGeneration(enrollment.StudentId, enrollment.CourseId);
        }
    }
}