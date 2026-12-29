using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Community;

public sealed class AnswerService : IAnswerService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReputationService _reputationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AnswerService> _logger;

    public AnswerService(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IReputationService reputationService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AnswerService> logger)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _reputationService = reputationService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AnswerDto> GetByIdAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        var question = await _dbContext.Questions
            .Include(q => q.Answers)
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Answers.Any(a => a.Id == answerId), cancellationToken)
            ?? throw new NotFoundException($"Answer {answerId} not found.");

        var answer = question.Answers.First(a => a.Id == answerId);
        return _mapper.Map<AnswerDto>(answer);
    }

    public async Task<IReadOnlyCollection<AnswerDto>> GetByQuestionIdAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _dbContext.Questions
            .Include(q => q.Answers)
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        return _mapper.Map<IReadOnlyCollection<AnswerDto>>(question.Answers);
    }

    public async Task<AnswerDto> PostAsync(
        CreateAnswerDto request,
        CancellationToken cancellationToken = default)
    {
        var authorId = _currentUserService.GetUserId();

        var question = await _dbContext.Questions
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == request.QuestionId, cancellationToken)
            ?? throw new NotFoundException($"Question {request.QuestionId} not found.");

        var answer = question.PostAnswer(authorId, request.Content);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Answer {AnswerId} posted on question {QuestionId} by user {AuthorId}",
            answer.Id, request.QuestionId, authorId);

        return _mapper.Map<AnswerDto>(answer);
    }

    public async Task<AnswerDto> UpdateAsync(
        Guid answerId,
        UpdateAnswerDto request,
        CancellationToken cancellationToken = default)
    {
        var (question, answer) = await GetQuestionAndAnswerAsync(answerId, cancellationToken);

        AssertAuthorOwnsAnswer(answer);

        answer.UpdateBody(request.Content);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Answer {AnswerId} on question {QuestionId} updated by user {UserId}",
            answerId, question.Id, _currentUserService.GetUserId());

        return _mapper.Map<AnswerDto>(answer);
    }

    public async Task AcceptAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        var (question, answer) = await GetQuestionAndAnswerAsync(answerId, cancellationToken);

        AssertQuestionOwnerAccepts(question);

        answer.Accept(question);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (answer.AuthorId != question.AuthorId)
        {
            await _reputationService.AwardAsync(
                answer.AuthorId,
                15,
                ReputationReason.AnswerAccepted,
                "Answer",
                answer.Id,
                idempotent: true,
                cancellationToken);
        }

        _logger.LogInformation("Answer {AnswerId} accepted for question {QuestionId} by user {UserId}",
            answerId, question.Id, _currentUserService.GetUserId());
    }

    public async Task UpVoteAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        await VoteAsync(answerId, 1, cancellationToken);
    }

    public async Task<VoteResultDto> VoteAsync(
        Guid answerId,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (value is not (1 or -1))
            throw new DomainException("Vote value must be 1 (upvote) or -1 (downvote).");

        var userId = _currentUserService.GetUserId();
        var (_, answer) = await GetQuestionAndAnswerAsync(answerId, cancellationToken);

        var existingVote = await _dbContext.Votes
            .FirstOrDefaultAsync(v =>
                v.UserId == userId &&
                v.TargetType == VoteTargetType.Answer &&
                v.TargetId == answerId,
                cancellationToken);

        int? resultingVote;
        int repDelta = 0;

        if (existingVote is null)
        {
            var vote = new Vote(userId, VoteTargetType.Answer, answerId, value);
            await _dbContext.Votes.AddAsync(vote, cancellationToken);

            if (value == 1) { answer.UpVote(); repDelta = 10; }
            else { answer.DownVote(); repDelta = -2; }

            resultingVote = value;
        }
        else if (existingVote.Value == value)
        {
            _dbContext.Votes.Remove(existingVote);

            if (value == 1) { answer.RemoveUpVote(); repDelta = -10; }
            else { answer.RemoveDownVote(); repDelta = 2; }

            resultingVote = null;
        }
        else
        {
            existingVote.UpdateValue(value);

            if (value == 1)
            {
                answer.RemoveDownVote();
                answer.UpVote();
                repDelta = 12;
            }
            else
            {
                answer.RemoveUpVote();
                answer.DownVote();
                repDelta = -12;
            }

            resultingVote = value;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (repDelta != 0 && answer.AuthorId != userId)
        {
            var reason = resultingVote switch
            {
                1 => ReputationReason.AnswerUpVoted,
                -1 => ReputationReason.AnswerDownVoted,
                _ => ReputationReason.VoteReverted
            };
            await _reputationService.AwardAsync(answer.AuthorId, repDelta, reason, "Answer", answer.Id, false, cancellationToken);
        }

        _logger.LogInformation("Answer {AnswerId} vote updated to {Vote} by user {UserId}",
            answerId, resultingVote, userId);

        return new VoteResultDto
        {
            TargetId = answer.Id,
            UpVoteCount = answer.UpVoteCount,
            DownVoteCount = answer.DownVoteCount,
            UserVote = resultingVote
        };
    }

    public async Task<int?> GetUserVoteAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.GetUserId();
        return await _dbContext.Votes
            .AsNoTracking()
            .Where(v => v.UserId == userId && v.TargetType == VoteTargetType.Answer && v.TargetId == answerId)
            .Select(v => (int?)v.Value)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        var (_, answer) = await GetQuestionAndAnswerAsync(answerId, cancellationToken);

        AssertAuthorOwnsAnswer(answer);

        answer.IsDeleted = true;
        answer.DeletedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Answer {AnswerId} soft-deleted by user {UserId}",
            answerId, _currentUserService.GetUserId());
    }

    private async Task<(Question question, Answer answer)> GetQuestionAndAnswerAsync(
        Guid answerId,
        CancellationToken cancellationToken)
    {
        var question = await _dbContext.Questions
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Answers.Any(a => a.Id == answerId), cancellationToken)
            ?? throw new NotFoundException($"Answer {answerId} not found.");

        var answer = question.Answers.First(a => a.Id == answerId);
        return (question, answer);
    }

    private void AssertAuthorOwnsAnswer(Answer answer)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (answer.AuthorId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized modification attempt on answer {AnswerId} by user {UserId} (owner: {OwnerId})",
                answer.Id, currentUserId, answer.AuthorId);
            throw new DomainException("You do not have permission to modify this answer.");
        }
    }

    private void AssertQuestionOwnerAccepts(Question question)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (question.AuthorId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized accept attempt on question {QuestionId} by user {UserId} (owner: {OwnerId})",
                question.Id, currentUserId, question.AuthorId);
            throw new DomainException("Only the question author can accept an answer.");
        }
    }
}
