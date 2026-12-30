using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Assignment;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Assignments;

public sealed class SubmissionService : ISubmissionService
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SubmissionService> _logger;

    public SubmissionService(
        IAssignmentRepository assignmentRepository,
        ICurrentUserService currentUserService,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ILogger<SubmissionService> logger)
    {
        _assignmentRepository = assignmentRepository;
        _currentUserService = currentUserService;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<SubmissionDto> GetByIdAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await FindAssignmentBySubmissionIdAsync(submissionId, cancellationToken);

        var submission = assignment.Submissions
            .FirstOrDefault(s => s.Id == submissionId);

        if(submission == null) 
            throw new NotFoundException($"Submission {submissionId} not found.");

        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<IReadOnlyCollection<SubmissionDto>> GetByAssignmentIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await GetAssignmentOrThrowAsync(assignmentId, cancellationToken);

        return _mapper.Map<IReadOnlyCollection<SubmissionDto>>(assignment.Submissions);
    }

    public async Task<int> GetSubmissionCountByAssignmentIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await GetAssignmentOrThrowAsync(assignmentId, cancellationToken);

        return assignment.Submissions.Count;
    }

    public async Task<SubmissionDto> GetByStudentAndAssignmentAsync(
        Guid studentId,
        Guid assignmentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await GetAssignmentOrThrowAsync(assignmentId, cancellationToken);

        var submission = assignment.Submissions
            .FirstOrDefault(s => s.StudentId == studentId)
            ?? throw new NotFoundException(
                $"No submission found for student {studentId} on assignment {assignmentId}.");

        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<SubmissionDto> SubmitAsync(
        CreateSubmissionDto dto,
        CancellationToken cancellationToken = default)
    {
        var studentId = _currentUserService.GetUserId();

        var assignment = await GetAssignmentOrThrowAsync(dto.AssignmentId, cancellationToken);

        var submission = assignment.Submit(
            studentId,
            dto.ContentType,
            dto.Content);

        _assignmentRepository.MarkSubmissionAsAdded(submission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Submission {SubmissionId} ({ContentType}) submitted by student {StudentId} for assignment {AssignmentId}",
            submission.Id, dto.ContentType, studentId, dto.AssignmentId);

        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task<SubmissionDto> GradeAsync(
        Guid submissionId,
        GradeSubmissionDto dto,
        CancellationToken cancellationToken = default)
    {
        var assignment = await FindAssignmentBySubmissionIdAsync(submissionId, cancellationToken);

        var submission = assignment.Submissions?.FirstOrDefault(s => s.Id == submissionId)
            ?? throw new NotFoundException($"Submission {submissionId} not found.");
        submission.Grade(submission.AssignmentId, dto.Score, dto.Feedback, assignment.MaxScore);

        _assignmentRepository.Update(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Submission {SubmissionId} for assignment {AssignmentId} graded {Score}/{MaxScore} by user {GraderId}",
            submissionId, submission.AssignmentId, dto.Score, assignment.MaxScore, _currentUserService.GetUserId());

        return _mapper.Map<SubmissionDto>(submission);
    }

    // -------------------------
    // Private helpers
    // -------------------------

    private async Task<Domain.Assessments.Aggregates.Assignment> GetAssignmentOrThrowAsync(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        return await _assignmentRepository.GetByIdAsync(assignmentId, cancellationToken)
            ?? throw new NotFoundException($"Assignment {assignmentId} not found.");
    }

    private async Task<Domain.Assessments.Aggregates.Assignment> FindAssignmentBySubmissionIdAsync(
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        return await _assignmentRepository.GetBySubmissionIdAsync(submissionId, cancellationToken)
            ?? throw new NotFoundException($"Submission {submissionId} not found.");
    }
}