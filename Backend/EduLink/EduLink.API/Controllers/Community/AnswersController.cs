using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Services.Community;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Community;

[Route("api/answers")]
[ApiController]
public class AnswersController : ControllerBase
{
    private readonly IAnswerService _answerService;
    private readonly ILogger<AnswersController> _logger;

    public AnswersController(IAnswerService answerService, ILogger<AnswersController> logger)
    {
        _answerService = answerService;
        _logger = logger;
    }

    [HttpGet("question/{questionId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByQuestion(Guid questionId, CancellationToken cancellationToken)
    {
        try
        {
            var answers = await _answerService.GetByQuestionIdAsync(questionId, cancellationToken);
            return Ok(answers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get answers for question {QuestionId}", questionId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var answer = await _answerService.GetByIdAsync(id, cancellationToken);
            return Ok(answer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get answer {AnswerId}", id);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateAnswerDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var answer = await _answerService.PostAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = answer.Id }, answer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create answer");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAnswerDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await _answerService.UpdateAsync(id, dto, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update answer {AnswerId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/accept")]
    [Authorize]
    public async Task<IActionResult> Accept(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _answerService.AcceptAsync(id, cancellationToken);
            return Ok(new { message = "Answer accepted." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to accept answer {AnswerId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/upvote")]
    [Authorize]
    public async Task<IActionResult> UpVote(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _answerService.UpVoteAsync(id, cancellationToken);
            return Ok(new { message = "Answer upvoted." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upvote answer {AnswerId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _answerService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete answer {AnswerId}", id);
            return BadRequest(new { message = ex.Message });
        }
    }
}
