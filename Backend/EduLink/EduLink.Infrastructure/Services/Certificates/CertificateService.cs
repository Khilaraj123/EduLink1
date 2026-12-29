using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Certificate;
using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Domain.Common;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.Learning.Aggregates;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Certificates;

public sealed class CertificateService : ICertificateService
{
    private readonly ICertificateRepository _certificateRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IPdfCertificateService _pdfService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CertificateService> _logger;

    public CertificateService(
        ICertificateRepository certificateRepository,
        IEnrollmentRepository enrollmentRepository,
        IUserRepository userRepository,
        ICourseRepository courseRepository,
        IPdfCertificateService pdfService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CertificateService> logger)
    {
        _certificateRepository = certificateRepository;
        _enrollmentRepository = enrollmentRepository;
        _userRepository = userRepository;
        _courseRepository = courseRepository;
        _pdfService = pdfService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CertificateDto> GetByIdAsync(
        Guid certificateId,
        CancellationToken cancellationToken = default)
    {
        var certificate = await _certificateRepository.GetByIdAsync(certificateId, cancellationToken)
            ?? throw new NotFoundException($"Certificate {certificateId} not found.");

        return _mapper.Map<CertificateDto>(certificate);
    }

    public async Task<IReadOnlyCollection<CertificateDto>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var certificates = await _certificateRepository.GetByUserIdAsync(userId, cancellationToken);

        return _mapper.Map<IReadOnlyCollection<CertificateDto>>(certificates);
    }

    public async Task<CertificateDto> GetByVerificationCodeAsync(
        string verificationCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(verificationCode))
            throw new DomainException("Verification code is required.");

        var certificates = await _certificateRepository.GetByVerificationCodeAsync(
            verificationCode,
            cancellationToken);

        var certificate = certificates.FirstOrDefault()
            ?? throw new NotFoundException($"Certificate with verification code '{verificationCode}' not found.");

        return _mapper.Map<CertificateDto>(certificate);
    }

    public async Task<CertificateDto> IssueAsync(
        Guid userId,
        Guid courseId,
        CancellationToken cancellationToken = default)
    {
        // Verify that the user completed the course
        var enrollments = await _enrollmentRepository.GetByStudentAndCourseAsync(
            userId,
            courseId,
            cancellationToken)
            ?? throw new DomainException($"No enrollment found for user {userId} in course {courseId}.");

        var enrollment = enrollments.FirstOrDefault()
            ?? throw new DomainException($"No enrollment found for user {userId} in course {courseId}.");

        if (!enrollment.IsCompleted) // ← Fixed: check on single enrollment, not collection
        {
            _logger.LogWarning(
                "Certificate issuance rejected: user {UserId} has not completed course {CourseId}",
                userId, courseId);
            throw new DomainException("User has not completed the course yet.");
        }

        // Check if certificate already exists
        var existingCertificates = await _certificateRepository.GetByUserIdAsync(userId, cancellationToken);

        var alreadyIssued = existingCertificates.FirstOrDefault(c => c.CourseId == courseId);

        if (alreadyIssued is not null)
        {
            _logger.LogWarning(
                "Certificate issuance rejected: certificate already issued for user {UserId} and course {CourseId}",
                userId, courseId);
            throw new DomainException("Certificate already issued for this course.");
        }

        // Create and issue the certificate
        var verificationCode = GenerateVerificationCode();

        var user = await GetUserAsync(userId, cancellationToken);
        var course = await GetCourseAsync(courseId, cancellationToken);
        var instructor = await _userRepository.GetByIdAsync(course.InstructorId, cancellationToken);

        var issuedAt = DateTime.UtcNow;
        var certificateId = Guid.NewGuid();

        var pdfUrl = await _pdfService.GenerateAndSaveCertificateAsync(
            new CertificateGenerationData
            {
                StudentName = user.FullName,
                CourseName = course.Title,
                InstructorName = instructor?.FullName ?? "EduLink Instructor",
                VerificationCode = verificationCode,
                IssuedDate = issuedAt,
                CertificateId = certificateId
            },
            cancellationToken);

        var certificate = new Certificate(
            userId,
            courseId,
            verificationCode,
            pdfUrl,
            issuedAt,
            certificateId);

        await _certificateRepository.AddAsync(certificate, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Certificate {CertificateId} (code: {VerificationCode}) issued to user {UserId} for course {CourseId}",
            certificate.Id, verificationCode, userId, courseId);

        return _mapper.Map<CertificateDto>(certificate) with
        {
            UserName = user.FullName,
            CourseName = course.Title
        };
    }

   
    // Private Helpers
    private async Task<User> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException($"User {userId} not found.");
    }

    private async Task<Course> GetCourseAsync(Guid courseId, CancellationToken cancellationToken = default)
    {
        return await _courseRepository.GetByIdAsync(courseId, cancellationToken)
            ?? throw new NotFoundException($"Course {courseId} not found.");
    }
    private static string GenerateVerificationCode()
    {
        var code = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
        return $"CERT-{code}";
    }
}