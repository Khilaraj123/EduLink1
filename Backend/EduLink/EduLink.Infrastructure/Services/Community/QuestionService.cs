using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Community;

public sealed class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IReputationService _reputationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<QuestionService> _logger;

    public QuestionService(
        IQuestionRepository questionRepository,
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IReputationService reputationService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<QuestionService> logger)
    {
        _questionRepository = questionRepository;
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _reputationService = reputationService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<QuestionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var questions = await _questionRepository.GetAllAsync(cancellationToken);

        return _mapper.Map<IReadOnlyCollection<QuestionDto>>(questions);
    }

    public async Task<QuestionDto> GetByIdAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _questionRepository.GetByIdAsync(questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        return _mapper.Map<QuestionDto>(question);
    }

    public async Task<IReadOnlyCollection<QuestionDto>> GetTrendingAsync(
        CancellationToken cancellationToken = default)
    {
        var questions = await _questionRepository.GetTrendingQuestionsAsync(cancellationToken);

        return _mapper.Map<IReadOnlyCollection<QuestionDto>>(questions);
    }

    public async Task<IReadOnlyCollection<QuestionDto>> SearchAsync(
        string keyword,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            throw new DomainException("Search keyword is required.");

        var questions = await _questionRepository.SearchAsync(keyword, cancellationToken);

        return _mapper.Map<IReadOnlyCollection<QuestionDto>>(questions);
    }

    public async Task<QuestionDto> CreateAsync(
        CreateQuestionDto request,
        CancellationToken cancellationToken = default)
    {
        var authorId = _currentUserService.GetUserId();

        var question = new Question(
            authorId: authorId,
            title: request.Title,
            body: request.Content,
            scope: request.Scope);

        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags)
            {
                question.AddTag(tag);
            }
        }

        if (request.AttachmentIds is not null)
        {
            foreach (var attachmentId in request.AttachmentIds)
            {
                question.AddAttachment(attachmentId);
            }
        }

        await _questionRepository.AddAsync(question, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Question '{Title}' created with ID {QuestionId} (scope: {Scope}) by user {AuthorId}",
            question.Title, question.Id, request.Scope, authorId);

        return _mapper.Map<QuestionDto>(question);
    }

    public async Task<QuestionDto> UpdateAsync(
        Guid questionId,
        UpdateQuestionDto request,
        CancellationToken cancellationToken = default)
    {
        var question = await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        AssertAuthorOwnsQuestion(question);

        question.UpdateContent(request.Title, request.Body);

        var currentTags = question.Tags.ToList();
        foreach (var tag in currentTags)
        {
            question.RemoveTag(tag);
        }

        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags)
            {
                question.AddTag(tag.ToString());
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Question {QuestionId} updated by user {UserId}",
            questionId, _currentUserService.GetUserId());

        return _mapper.Map<QuestionDto>(question);
    }

    public async Task DeleteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _questionRepository.GetByIdAsync(questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        AssertAuthorOwnsQuestion(question);

        question.IsDeleted = true;
        question.DeletedAt = DateTime.UtcNow;

        _questionRepository.Update(question);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Question {QuestionId} soft-deleted by user {UserId}",
            questionId, _currentUserService.GetUserId());
    }

    public async Task UpVoteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        await VoteAsync(questionId, 1, cancellationToken);
    }

    public async Task DownVoteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        await VoteAsync(questionId, -1, cancellationToken);
    }

    public async Task<VoteResultDto> VoteAsync(
        Guid questionId,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (value is not (1 or -1))
            throw new DomainException("Vote value must be 1 (upvote) or -1 (downvote).");

        var userId = _currentUserService.GetUserId();
        var question = await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        var existingVote = await _dbContext.Votes
            .FirstOrDefaultAsync(v =>
                v.UserId == userId &&
                v.TargetType == VoteTargetType.Question &&
                v.TargetId == questionId,
                cancellationToken);

        int? resultingVote;
        int repDelta = 0;

        if (existingVote is null)
        {
            var vote = new Vote(userId, VoteTargetType.Question, questionId, value);
            await _dbContext.Votes.AddAsync(vote, cancellationToken);

            if (value == 1) { question.UpVote(); repDelta = 5; }
            else { question.DownVote(); repDelta = -2; }

            resultingVote = value;
        }
        else if (existingVote.Value == value)
        {
            _dbContext.Votes.Remove(existingVote);

            if (value == 1) { question.RemoveUpVote(); repDelta = -5; }
            else { question.RemoveDownVote(); repDelta = 2; }

            resultingVote = null;
        }
        else
        {
            existingVote.UpdateValue(value);

            if (value == 1)
            {
                question.RemoveDownVote();
                question.UpVote();
                repDelta = 7;
            }
            else
            {
                question.RemoveUpVote();
                question.DownVote();
                repDelta = -7;
            }

            resultingVote = value;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (repDelta != 0 && question.AuthorId != userId)
        {
            var reason = resultingVote switch
            {
                1 => ReputationReason.QuestionUpVoted,
                -1 => ReputationReason.QuestionDownVoted,
                _ => ReputationReason.VoteReverted
            };
            await _reputationService.AwardAsync(question.AuthorId, repDelta, reason, "Question", question.Id, false, cancellationToken);
        }

        _logger.LogInformation("Question {QuestionId} vote updated to {Vote} by user {UserId}",
            questionId, resultingVote, userId);

        return new VoteResultDto
        {
            TargetId = question.Id,
            UpVoteCount = question.UpVoteCount,
            DownVoteCount = question.DownVoteCount,
            UserVote = resultingVote
        };
    }

    public async Task<int?> GetUserVoteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.GetUserId();
        return await _dbContext.Votes
            .AsNoTracking()
            .Where(v => v.UserId == userId && v.TargetType == VoteTargetType.Question && v.TargetId == questionId)
            .Select(v => (int?)v.Value)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private void AssertAuthorOwnsQuestion(Question question)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (question.AuthorId != currentUserId)
        {
            _logger.LogWarning(
                "Unauthorized modification attempt on question {QuestionId} by user {UserId} (owner: {OwnerId})",
                question.Id, currentUserId, question.AuthorId);
            throw new DomainException("You do not have permission to modify this question.");
        }
    }
}
