using AutoMapper;
using EduLink.Application.Common.Exceptions;
using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Infrastructure.Services.Community;

public sealed class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public QuestionService(
        IQuestionRepository questionRepository,
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _questionRepository = questionRepository;
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
    }

    public async Task UpVoteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        question.UpVote();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DownVoteAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            ?? throw new NotFoundException($"Question {questionId} not found.");

        question.DownVote();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void AssertAuthorOwnsQuestion(Question question)
    {
        var currentUserId = _currentUserService.GetUserId();

        if (question.AuthorId != currentUserId)
            throw new DomainException("You do not have permission to modify this question.");
    }
}
