using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Infrastructure.Services.Community;

public sealed class AnswerService : IAnswerService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AnswerService(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
    }

    public async Task UpVoteAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        var (_, answer) = await GetQuestionAndAnswerAsync(answerId, cancellationToken);

        answer.UpVote();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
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
            throw new DomainException("You do not have permission to modify this answer.");
    }

    private void AssertQuestionOwnerAccepts(Question question)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (question.AuthorId != currentUserId)
            throw new DomainException("Only the question author can accept an answer.");
    }
}
