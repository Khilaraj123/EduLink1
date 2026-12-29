using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Learning.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Courses;

[Route("api/quizzes")]
[ApiController]
[Authorize]
public class QuizzesController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public QuizzesController(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    [HttpGet("course/{courseId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCourse(Guid courseId, CancellationToken cancellationToken)
    {
        var quizzes = await _dbContext.Quizzes
            .AsNoTracking()
            .Where(q => q.CourseId == courseId)
            .Select(q => new
            {
                q.Id,
                q.CourseId,
                q.LessonId,
                q.Title,
                q.PassingScorePercent,
                q.MaxAttempts,
                q.TimeLimitMinutes
            })
            .ToListAsync(cancellationToken);

        return Ok(quizzes);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var quiz = await _dbContext.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions.OrderBy(x => x.OrderIndex))
            .ThenInclude(x => x.Options.OrderBy(o => o.OrderIndex))
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);

        if (quiz is null)
            return NotFound(new { message = $"Quiz {id} not found." });

        return Ok(new
        {
            quiz.Id,
            quiz.CourseId,
            quiz.LessonId,
            quiz.Title,
            quiz.PassingScorePercent,
            quiz.MaxAttempts,
            quiz.TimeLimitMinutes,
            Questions = quiz.Questions.Select(q => new
            {
                q.Id,
                q.Prompt,
                q.Points,
                q.OrderIndex,
                Options = q.Options.Select(o => new { o.Id, o.Text, o.OrderIndex })
            })
        });
    }

    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateQuizRequest request, CancellationToken cancellationToken)
    {
        var quiz = new Quiz(
            request.CourseId,
            request.Title,
            request.PassingScorePercent,
            request.MaxAttempts,
            request.LessonId,
            request.TimeLimitMinutes);

        foreach (var q in request.Questions)
        {
            var question = quiz.AddQuestion(q.Prompt, q.Points, q.OrderIndex);
            foreach (var o in q.Options)
            {
                question.AddOption(o.Text, o.IsCorrect, o.OrderIndex);
            }
        }

        await _dbContext.Quizzes.AddAsync(quiz, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = quiz.Id }, new { quiz.Id, quiz.Title });
    }

    [HttpPost("{id:guid}/attempts")]
    public async Task<IActionResult> SubmitAttempt(
        Guid id,
        [FromBody] SubmitQuizAttemptRequest request,
        CancellationToken cancellationToken)
    {
        var quiz = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options)
            .Include(q => q.Attempts)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);

        if (quiz is null)
            return NotFound(new { message = $"Quiz {id} not found." });

        var studentId = _currentUserService.GetUserId();
        var attempt = quiz.SubmitAttempt(studentId, request.Answers);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            attempt.Id,
            attempt.AttemptNumber,
            attempt.ScorePoints,
            attempt.MaxPoints,
            attempt.ScorePercent,
            attempt.Passed,
            attempt.CompletedAt
        });
    }

    [HttpGet("{id:guid}/attempts/me")]
    public async Task<IActionResult> GetMyAttempts(Guid id, CancellationToken cancellationToken)
    {
        var studentId = _currentUserService.GetUserId();
        var attempts = await _dbContext.QuizAttempts
            .AsNoTracking()
            .Where(a => a.QuizId == id && a.StudentId == studentId)
            .OrderByDescending(a => a.AttemptNumber)
            .ToListAsync(cancellationToken);

        return Ok(attempts);
    }

    public sealed record CreateQuizRequest(
        Guid CourseId,
        string Title,
        decimal PassingScorePercent,
        int MaxAttempts,
        Guid? LessonId,
        int? TimeLimitMinutes,
        IReadOnlyCollection<CreateQuizQuestionRequest> Questions);

    public sealed record CreateQuizQuestionRequest(
        string Prompt,
        decimal Points,
        int OrderIndex,
        IReadOnlyCollection<CreateQuizOptionRequest> Options);

    public sealed record CreateQuizOptionRequest(
        string Text,
        bool IsCorrect,
        int OrderIndex);

    public sealed record SubmitQuizAttemptRequest(
        Dictionary<Guid, Guid> Answers);
}
