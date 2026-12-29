using EduLink.Application.DTOs.Classroom;
using EduLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers.Classrooms
{
    [Route("api/classroom")]
    [ApiController]
    [Authorize]
    public class ClassroomsController : ControllerBase
    {
        private readonly IClassroomService _classroomService;

        public ClassroomsController(IClassroomService classroomService)
        {
            _classroomService = classroomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var classrooms = await _classroomService.GetAllAsync(cancellationToken);
            return Ok(classrooms);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var classroom = await _classroomService.GetByIdAsync(id, cancellationToken);

            if (classroom is null)
                return NotFound();

            return Ok(classroom);
        }

        [HttpPost]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateClassroomDto dto,
            CancellationToken cancellationToken)
        {
            var classroom = await _classroomService.CreateAsync(
                dto,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = classroom.Id },
                classroom);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateClassroomDto dto,
            CancellationToken cancellationToken)
        {
            var updated = await _classroomService.UpdateAsync(
                id,
                dto,
                cancellationToken);

            if (updated == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await _classroomService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
