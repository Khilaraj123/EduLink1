using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Classroom;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Common;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Classroom;

public sealed class ClassroomService : IClassroomService
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ClassroomService> _logger;

    public ClassroomService(
        IClassroomRepository classroomRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ClassroomService> logger)
    {
        _classroomRepository = classroomRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }


    public async Task<IReadOnlyCollection<ClassroomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var classrooms = await _classroomRepository.GetAllAsync(cancellationToken);

        return _mapper.Map<IReadOnlyCollection<ClassroomDto>>(classrooms);
    }

    public async Task<ClassroomDto> GetByIdAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken)
            ?? throw new NotFoundException($"Classroom {classroomId} not found.");

        return _mapper.Map<ClassroomDto>(classroom);
    }

    public async Task<IReadOnlyCollection<ClassroomDto>> GetByInstructorIdAsync(
        Guid instructorId,
        CancellationToken cancellationToken = default)
    {
        var classrooms = await _classroomRepository.GetByInstructorIdAsync(
            instructorId,
            cancellationToken);

        return _mapper.Map<IReadOnlyCollection<ClassroomDto>>(classrooms);
    }

    public async Task<ClassroomDto> GetByInviteCodeAsync(
        string inviteCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(inviteCode))
            throw new DomainException("Invite code is required.");

        var classrooms = await _classroomRepository.GetByInviteCodeAsync(
            inviteCode,
            cancellationToken);

        var classroom = classrooms.FirstOrDefault()
            ?? throw new NotFoundException($"Classroom with invite code '{inviteCode}' not found.");

        return _mapper.Map<ClassroomDto>(classroom);
    }

    public async Task<ClassroomDto> CreateAsync(
        CreateClassroomDto request,
        CancellationToken cancellationToken = default)
    {
        var instructorId = _currentUserService.GetUserId();

        var inviteCode = GenerateInviteCode();

        var classroom = new Domain.Classrooms.Aggregates.Classroom(
            name: request.Name,
            inviteCode: inviteCode,
            instructorId: instructorId,
            courseId: request.CourseId,
            description: request.Description);

        await _classroomRepository.AddAsync(classroom, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Classroom '{Name}' created with ID {ClassroomId} (inviteCode: {InviteCode}) by instructor {InstructorId}",
            classroom.Name, classroom.Id, classroom.InviteCode, instructorId);

        return _mapper.Map<ClassroomDto>(classroom);
    }

    public async Task<ClassroomDto> UpdateAsync(
        Guid classroomId,
        UpdateClassroomDto request,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);

        AssertInstructorOwnsClassroom(classroom);

        classroom.UpdateDetails(request.Name, request.Description);

        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classroom {ClassroomId} updated by user {UserId}",
            classroomId, _currentUserService.GetUserId());

        return _mapper.Map<ClassroomDto>(classroom);
    }

    public async Task ActivateAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);

        AssertInstructorOwnsClassroom(classroom);

        classroom.Activate();

        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classroom {ClassroomId} activated by user {UserId}",
            classroomId, _currentUserService.GetUserId());
    }

    public async Task DeactivateAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);

        AssertInstructorOwnsClassroom(classroom);

        classroom.Deactivate();

        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classroom {ClassroomId} deactivated by user {UserId}",
            classroomId, _currentUserService.GetUserId());
    }

    public async Task DeleteAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);

        AssertInstructorOwnsClassroom(classroom);

        classroom.IsDeleted = true;
        classroom.DeletedAt = DateTime.UtcNow;

        _classroomRepository.Update(classroom);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Classroom {ClassroomId} soft-deleted by user {UserId}",
            classroomId, _currentUserService.GetUserId());
    }

    // ----------------------
    // Private Helpers
    // ----------------------

    private async Task<Domain.Classrooms.Aggregates.Classroom> GetClassroomOrThrowAsync(
        Guid classroomId,
        CancellationToken cancellationToken)
    {
        return await _classroomRepository.GetByIdAsync(classroomId, cancellationToken)
            ?? throw new NotFoundException($"Classroom {classroomId} not found.");
    }

    private void AssertInstructorOwnsClassroom(Domain.Classrooms.Aggregates.Classroom classroom)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (classroom.InstructorId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized modification attempt on classroom {ClassroomId} by user {UserId} (owner: {OwnerId})",
                classroom.Id, currentUserId, classroom.InstructorId);
            throw new DomainException("You do not have permission to modify this classroom.");
        }
    }

    private static string GenerateInviteCode()
    {
        // Generate a short, unique invite code: 8 random alphanumeric characters
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var code = new string(Enumerable
            .Range(0, 8)
            .Select(_ => chars[random.Next(chars.Length)])
            .ToArray());

        return code;
    }

}