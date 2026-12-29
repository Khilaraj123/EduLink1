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

public sealed class CommentService : ICommentService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CommentService> _logger;

    public CommentService(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CommentService> logger)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<CommentDto>> GetByTargetAsync(
        VoteTargetType targetType,
        Guid targetId,
        CancellationToken cancellationToken = default)
    {
        var comments = await _dbContext.Comments
            .AsNoTracking()
            .Where(c => c.TargetType == targetType && c.TargetId == targetId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        return _mapper.Map<IReadOnlyCollection<CommentDto>>(comments);
    }

    public async Task<CommentDto> CreateAsync(
        CreateCommentDto request,
        CancellationToken cancellationToken = default)
    {
        var authorId = _currentUserService.GetUserId();

        var exists = request.TargetType switch
        {
            VoteTargetType.Question => await _dbContext.Questions.AnyAsync(q => q.Id == request.TargetId, cancellationToken),
            VoteTargetType.Answer => await _dbContext.Answers.AnyAsync(a => a.Id == request.TargetId, cancellationToken),
            _ => throw new DomainException($"Unsupported target type: {request.TargetType}.")
        };

        if (!exists)
            throw new NotFoundException($"{request.TargetType} {request.TargetId} not found.");

        var comment = new Comment(authorId, request.TargetType, request.TargetId, request.Body);
        await _dbContext.Comments.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Comment {CommentId} added on {TargetType} {TargetId} by user {AuthorId}",
            comment.Id, request.TargetType, request.TargetId, authorId);

        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<CommentDto> UpdateAsync(
        Guid commentId,
        UpdateCommentDto request,
        CancellationToken cancellationToken = default)
    {
        var comment = await _dbContext.Comments
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken)
            ?? throw new NotFoundException($"Comment {commentId} not found.");

        AssertAuthorOwnsComment(comment);

        comment.UpdateBody(request.Body);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CommentDto>(comment);
    }

    public async Task DeleteAsync(
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        var comment = await _dbContext.Comments
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken)
            ?? throw new NotFoundException($"Comment {commentId} not found.");

        AssertAuthorOwnsComment(comment);

        comment.IsDeleted = true;
        comment.DeletedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void AssertAuthorOwnsComment(Comment comment)
    {
        var currentUserId = _currentUserService.GetUserId();
        if (comment.AuthorId != currentUserId)
            throw new DomainException("You do not have permission to modify this comment.");
    }
}
