using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Classroom;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Classroom;

public sealed class ClassroomService : IClassroomService
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ClassroomService> _logger;

    public ClassroomService(
        IClassroomRepository classroomRepository,
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ClassroomService> logger)
    {
        _classroomRepository = classroomRepository;
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<ClassroomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.GetUserId();
        var classrooms = await _classroomRepository.GetVisibleToUserAsync(currentUserId, cancellationToken);
        var memberCounts = await _classroomRepository.GetMemberCountsAsync(
            classrooms.Select(c => c.Id),
            cancellationToken);

        return classrooms
            .Select(c => _mapper.Map<ClassroomDto>(c) with
            {
                MemberCount = memberCounts.GetValueOrDefault(c.Id, 0)
            })
            .ToList();
    }

    public async Task<ClassroomDto> GetByIdAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken)
            ?? throw new NotFoundException($"Classroom {classroomId} not found.");

        await AssertUserCanViewClassroomAsync(classroom, cancellationToken);

        var memberCounts = await _classroomRepository.GetMemberCountsAsync(
            [classroom.Id],
            cancellationToken);

        return _mapper.Map<ClassroomDto>(classroom) with
        {
            MemberCount = memberCounts.GetValueOrDefault(classroom.Id, 0)
        };
    }

    public async Task<IReadOnlyCollection<ClassroomDto>> GetByInstructorIdAsync(
        Guid instructorId,
        CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.GetUserId();
        if (instructorId != currentUserId)
            throw new ForbiddenAccessException("You can only view your own classrooms.");

        var classrooms = await _classroomRepository.GetByInstructorIdAsync(
            instructorId,
            cancellationToken);

        var memberCounts = await _classroomRepository.GetMemberCountsAsync(
            classrooms.Select(c => c.Id),
            cancellationToken);

        return classrooms
            .Select(c => _mapper.Map<ClassroomDto>(c) with
            {
                MemberCount = memberCounts.GetValueOrDefault(c.Id, 0)
            })
            .ToList();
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

        await AssertUserCanViewClassroomAsync(classroom, cancellationToken);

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

    public async Task<Guid> JoinByInviteCodeAsync(
        string inviteCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(inviteCode))
            throw new DomainException("Invite code is required.");

        var currentUserId = _currentUserService.GetUserId();
        var matches = await _classroomRepository.GetByInviteCodeAsync(inviteCode, cancellationToken);
        var classroom = matches.FirstOrDefault()
            ?? throw new NotFoundException($"Classroom with invite code '{inviteCode.Trim()}' not found.");

        if (!classroom.IsActive)
            throw new DomainException("This classroom is currently inactive.");

        if (classroom.InstructorId == currentUserId)
            return classroom.Id;

        var alreadyMember = await _classroomRepository.IsMemberAsync(
            classroom.Id,
            currentUserId,
            cancellationToken);

        if (alreadyMember)
            throw new DomainException("You are already a member of this classroom.");

        var member = new ClassroomMember(classroom.Id, currentUserId, "student");
        await _classroomRepository.AddMemberAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "User {UserId} joined classroom {ClassroomId} via invite code",
            currentUserId, classroom.Id);

        return classroom.Id;
    }

    public async Task<IReadOnlyCollection<ClassroomMemberDto>> GetMembersAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);
        await AssertUserCanViewClassroomAsync(classroom, cancellationToken);

        var members = await _classroomRepository.GetMembersAsync(classroomId, cancellationToken);
        var userIds = members
            .Select(m => m.UserId)
            .Append(classroom.InstructorId)
            .Distinct()
            .ToList();

        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var result = new List<ClassroomMemberDto>();

        if (members.All(m => m.UserId != classroom.InstructorId))
        {
            users.TryGetValue(classroom.InstructorId, out var instUser);
            result.Add(new ClassroomMemberDto
            {
                UserId = classroom.InstructorId,
                ClassroomId = classroom.Id,
                FullName = instUser?.FullName ?? "Instructor",
                AvatarUrl = instUser?.AvatarUrl,
                Role = "instructor",
                JoinedAt = classroom.CreatedAt
            });
        }

        foreach (var member in members)
        {
            users.TryGetValue(member.UserId, out var user);
            result.Add(new ClassroomMemberDto
            {
                UserId = member.UserId,
                ClassroomId = member.ClassroomId,
                FullName = user?.FullName ?? "Student",
                AvatarUrl = user?.AvatarUrl,
                Role = member.Role,
                JoinedAt = member.JoinedAt
            });
        }

        return result;
    }

    public async Task RemoveMemberAsync(
        Guid classroomId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);
        var currentUserId = _currentUserService.GetUserId();

        if (classroom.InstructorId != currentUserId && userId != currentUserId)
            throw new ForbiddenAccessException("You do not have permission to remove this member.");

        var member = await _classroomRepository.GetMemberAsync(classroomId, userId, cancellationToken)
            ?? throw new NotFoundException("Classroom member not found.");

        _classroomRepository.RemoveMember(member);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "User {TargetUserId} removed from classroom {ClassroomId} by {ActorUserId}",
            userId, classroomId, currentUserId);
    }

    public async Task<IReadOnlyCollection<ClassroomAnnouncementDto>> GetAnnouncementsAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);
        await AssertUserCanViewClassroomAsync(classroom, cancellationToken);

        var announcements = await _dbContext.ClassroomAnnouncements
            .AsNoTracking()
            .Where(a => a.ClassroomId == classroomId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

        if (announcements.Count == 0)
            return Array.Empty<ClassroomAnnouncementDto>();

        var authorIds = announcements.Select(a => a.AuthorId).Distinct().ToList();
        var authors = await _dbContext.Users
            .AsNoTracking()
            .Where(u => authorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        return announcements
            .Select(a =>
            {
                authors.TryGetValue(a.AuthorId, out var author);
                return new ClassroomAnnouncementDto
                {
                    Id = a.Id,
                    ClassroomId = a.ClassroomId,
                    AuthorId = a.AuthorId,
                    AuthorName = author?.FullName ?? "Member",
                    AuthorRole = a.AuthorId == classroom.InstructorId ? "instructor" : "student",
                    Title = a.Title,
                    Content = a.Content,
                    IsScheduled = a.IsScheduled,
                    ScheduledFor = a.ScheduledFor,
                    CreatedAt = a.CreatedAt,
                    Attachments = Array.Empty<string>()
                };
            })
            .ToList();
    }

    public async Task<ClassroomAnnouncementDto> CreateAnnouncementAsync(
        Guid classroomId,
        CreateClassroomAnnouncementDto request,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);
        await AssertUserCanViewClassroomAsync(classroom, cancellationToken);

        var currentUserId = _currentUserService.GetUserId();
        var announcement = new ClassroomAnnouncement(
            classroomId: classroomId,
            authorId: currentUserId,
            title: request.Title,
            content: request.Content,
            isScheduled: request.IsScheduled,
            scheduledFor: request.ScheduledFor);

        await _dbContext.ClassroomAnnouncements.AddAsync(announcement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var author = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserId, cancellationToken);

        _logger.LogInformation(
            "Announcement '{Title}' ({AnnouncementId}) created in classroom {ClassroomId} by user {UserId}",
            announcement.Title, announcement.Id, classroomId, currentUserId);

        return new ClassroomAnnouncementDto
        {
            Id = announcement.Id,
            ClassroomId = announcement.ClassroomId,
            AuthorId = announcement.AuthorId,
            AuthorName = author?.FullName ?? "Member",
            AuthorRole = currentUserId == classroom.InstructorId ? "instructor" : "student",
            Title = announcement.Title,
            Content = announcement.Content,
            IsScheduled = announcement.IsScheduled,
            ScheduledFor = announcement.ScheduledFor,
            CreatedAt = announcement.CreatedAt,
            Attachments = Array.Empty<string>()
        };
    }

    public async Task DeleteAnnouncementAsync(
        Guid classroomId,
        Guid announcementId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await GetClassroomOrThrowAsync(classroomId, cancellationToken);
        var currentUserId = _currentUserService.GetUserId();

        var announcement = await _dbContext.ClassroomAnnouncements
            .FirstOrDefaultAsync(
                a => a.Id == announcementId && a.ClassroomId == classroomId,
                cancellationToken)
            ?? throw new NotFoundException($"Announcement {announcementId} not found.");

        if (classroom.InstructorId != currentUserId && announcement.AuthorId != currentUserId)
            throw new ForbiddenAccessException("You do not have permission to delete this announcement.");

        _dbContext.ClassroomAnnouncements.Remove(announcement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Announcement {AnnouncementId} deleted from classroom {ClassroomId} by user {UserId}",
            announcementId, classroomId, currentUserId);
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

    private async Task AssertUserCanViewClassroomAsync(
        Domain.Classrooms.Aggregates.Classroom classroom,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.GetUserId();
        if (classroom.InstructorId == currentUserId)
            return;

        var isMember = await _classroomRepository.IsMemberAsync(
            classroom.Id,
            currentUserId,
            cancellationToken);

        if (!isMember)
            throw new ForbiddenAccessException("You can only view classrooms you created or joined.");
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
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        var code = new string(Enumerable
            .Range(0, 8)
            .Select(_ => chars[random.Next(chars.Length)])
            .ToArray());

        return code;
    }
}
