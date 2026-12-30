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

        [HttpPost("join")]
        public async Task<IActionResult> Join(
            [FromBody] JoinClassroomDto dto,
            CancellationToken cancellationToken)
        {
            var classroomId = await _classroomService.JoinByInviteCodeAsync(
                dto.InviteCode,
                cancellationToken);

            return Ok(new { classroomId });
        }

        [HttpGet("{id:guid}/members")]
        public async Task<IActionResult> GetMembers(
            Guid id,
            CancellationToken cancellationToken)
        {
            var members = await _classroomService.GetMembersAsync(id, cancellationToken);
            return Ok(members);
        }

        [HttpDelete("{id:guid}/members/{userId:guid}")]
        public async Task<IActionResult> RemoveMember(
            Guid id,
            Guid userId,
            CancellationToken cancellationToken)
        {
            await _classroomService.RemoveMemberAsync(id, userId, cancellationToken);
            return NoContent();
        }

        [HttpGet("{id:guid}/announcements")]
        public async Task<IActionResult> GetAnnouncements(
            Guid id,
            CancellationToken cancellationToken)
        {
            var announcements = await _classroomService.GetAnnouncementsAsync(id, cancellationToken);
            return Ok(announcements);
        }

        [HttpPost("{id:guid}/announcements")]
        public async Task<IActionResult> CreateAnnouncement(
            Guid id,
            [FromBody] CreateClassroomAnnouncementDto dto,
            CancellationToken cancellationToken)
        {
            var announcement = await _classroomService.CreateAnnouncementAsync(id, dto, cancellationToken);
            return Created($"/api/classroom/{id}/announcements/{announcement.Id}", announcement);
        }

        [HttpDelete("{id:guid}/announcements/{announcementId:guid}")]
        public async Task<IActionResult> DeleteAnnouncement(
            Guid id,
            Guid announcementId,
            CancellationToken cancellationToken)
        {
            await _classroomService.DeleteAnnouncementAsync(id, announcementId, cancellationToken);
            return NoContent();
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
