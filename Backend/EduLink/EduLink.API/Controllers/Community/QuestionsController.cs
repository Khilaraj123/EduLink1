using EduLink.Application.DTOs.Community;
using EduLink.Application.Interfaces.Services.Community;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Community
{
    [Route("api/questions")]
    [ApiController]
    [Authorize]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var questions = await _questionService.GetAllAsync(cancellationToken);
            return Ok(questions);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var question = await _questionService.GetByIdAsync(id, cancellationToken);

            if (question is null)
                return NotFound();

            return Ok(question);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateQuestionDto dto,
            CancellationToken cancellationToken)
        {
            var question = await _questionService.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = question.Id },
                question);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateQuestionDto dto,
            CancellationToken cancellationToken)
        {
            var updated = await _questionService.UpdateAsync(
                id,
                dto,
                cancellationToken);

            if (updated == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await  _questionService.DeleteAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        [HttpPost("{id:guid}/vote")]
        public async Task<IActionResult> Vote(
            Guid id,
            [FromBody] VoteRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, dto.Value, cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/upvote")]
        public async Task<IActionResult> UpVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, 1, cancellationToken);
            return Ok(result);
        }

        [HttpPost("{id:guid}/downvote")]
        public async Task<IActionResult> DownVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _questionService.VoteAsync(id, -1, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}/vote")]
        public async Task<IActionResult> GetUserVote(
            Guid id,
            CancellationToken cancellationToken)
        {
            var vote = await _questionService.GetUserVoteAsync(id, cancellationToken);
            return Ok(new { targetId = id, userVote = vote });
        }
    }
}