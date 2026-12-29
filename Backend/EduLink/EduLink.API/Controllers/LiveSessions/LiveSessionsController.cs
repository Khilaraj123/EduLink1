using System.Text;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Classrooms.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EduLink.API.Controllers.LiveSessions;

[Route("api/livesessions")]
[ApiController]
[Authorize]
public class LiveSessionsController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly string _mediaServerUrl;

    public LiveSessionsController(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _mediaServerUrl = configuration["MediaServer:PublicUrl"] ?? "http://localhost:5000";
    }

    [HttpGet("classroom/{classroomId:guid}")]
    public async Task<IActionResult> GetByClassroom(Guid classroomId, CancellationToken cancellationToken)
    {
        var sessions = await _dbContext.LiveSessions
            .AsNoTracking()
            .Where(s => s.ClassroomId == classroomId)
            .OrderByDescending(s => s.ScheduledAt)
            .Select(s => new
            {
                s.Id,
                s.ClassroomId,
                s.Title,
                s.Description,
                s.MeetingRoomId,
                s.ScheduledAt,
                s.StartedAt,
                s.EndedAt,
                s.RecordingUrl,
                s.AttendeeCount,
                IsLive = s.StartedAt.HasValue && !s.EndedAt.HasValue,
                MediaServerUrl = _mediaServerUrl
            })
            .ToListAsync(cancellationToken);

        return Ok(sessions);
    }

    [HttpPost("classroom/{classroomId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateSession(
        Guid classroomId,
        [FromBody] CreateLiveSessionRequest request,
        CancellationToken cancellationToken)
    {
        var classroom = await _dbContext.Classrooms
            .Include(c => c.LiveSessions)
            .FirstOrDefaultAsync(c => c.Id == classroomId, cancellationToken);

        if (classroom is null)
            return NotFound(new { message = $"Classroom {classroomId} not found." });

        var scheduledAt = request.StartImmediately
            ? DateTime.UtcNow
            : request.ScheduledAt ?? DateTime.UtcNow.AddMinutes(5);

        var session = classroom.ScheduleSession(
            scheduledAt,
            request.Title,
            request.Description,
            request.StartImmediately);

        await _dbContext.LiveSessions.AddAsync(session, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            session.Id,
            session.ClassroomId,
            session.Title,
            session.Description,
            session.MeetingRoomId,
            session.ScheduledAt,
            session.StartedAt,
            IsLive = session.StartedAt.HasValue && !session.EndedAt.HasValue,
            SharePath = $"/live/{session.Id}",
            MediaServerUrl = _mediaServerUrl
        });
    }

    [HttpPost("{sessionId:guid}/start")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> StartSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.LiveSessions
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

        if (session is null)
            return NotFound(new { message = $"Live session {sessionId} not found." });

        session.Start();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            session.Id,
            session.MeetingRoomId,
            session.StartedAt,
            MediaServerUrl = _mediaServerUrl
        });
    }

    [HttpPost("{sessionId:guid}/end")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> EndSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.LiveSessions
            .Include(s => s.AttendanceRecords)
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

        if (session is null)
            return NotFound(new { message = $"Live session {sessionId} not found." });

        foreach (var active in session.AttendanceRecords.Where(a => !a.LeftAt.HasValue))
        {
            active.RecordLeave();
        }

        session.End(session.AttendanceRecords.Count);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { session.Id, session.EndedAt, session.AttendeeCount });
    }

    [HttpPost("{sessionId:guid}/join")]
    public async Task<IActionResult> JoinSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.LiveSessions
            .Include(s => s.AttendanceRecords)
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

        if (session is null)
            return NotFound(new { message = $"Live session {sessionId} not found." });

        var userId = _currentUserService.GetUserId();
        var attendance = session.RecordJoin(userId);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            session.Id,
            session.ClassroomId,
            session.Title,
            session.MeetingRoomId,
            MediaServerUrl = _mediaServerUrl,
            JoinedAt = attendance.JoinedAt,
            AttendeeCount = session.AttendeeCount
        });
    }

    [HttpPost("{sessionId:guid}/leave")]
    public async Task<IActionResult> LeaveSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.LiveSessions
            .Include(s => s.AttendanceRecords)
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

        if (session is null)
            return NotFound(new { message = $"Live session {sessionId} not found." });

        var userId = _currentUserService.GetUserId();
        session.RecordLeave(userId);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { message = "Left live session." });
    }

    [HttpGet("{sessionId:guid}/attendance")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GetAttendance(Guid sessionId, CancellationToken cancellationToken)
    {
        var records = await _dbContext.SessionAttendances
            .AsNoTracking()
            .Where(a => a.LiveSessionId == sessionId)
            .OrderBy(a => a.JoinedAt)
            .ToListAsync(cancellationToken);

        return Ok(records);
    }

    [HttpGet("{sessionId:guid}/attendance/export")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> ExportAttendanceCsv(Guid sessionId, CancellationToken cancellationToken)
    {
        var records = await _dbContext.SessionAttendances
            .AsNoTracking()
            .Where(a => a.LiveSessionId == sessionId)
            .OrderBy(a => a.JoinedAt)
            .ToListAsync(cancellationToken);

        var sb = new StringBuilder();
        sb.AppendLine("StudentId,JoinedAt,LeftAt,DurationSeconds");
        foreach (var r in records)
        {
            sb.AppendLine($"{r.StudentId},{r.JoinedAt:O},{r.LeftAt:O},{r.DurationSeconds}");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"attendance-{sessionId}.csv");
    }

    [HttpGet("classroom/{classroomId:guid}/notes")]
    public async Task<IActionResult> GetNotes(Guid classroomId, CancellationToken cancellationToken)
    {
        var notes = await _dbContext.ClassroomNotes
            .AsNoTracking()
            .Where(n => n.ClassroomId == classroomId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(notes);
    }

    [HttpPost("classroom/{classroomId:guid}/notes")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateNote(
        Guid classroomId,
        [FromBody] CreateClassroomNoteRequest request,
        CancellationToken cancellationToken)
    {
        var authorId = _currentUserService.GetUserId();
        var note = new ClassroomNote(classroomId, authorId, request.Title, request.Content, request.FileUrl);
        await _dbContext.ClassroomNotes.AddAsync(note, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(note);
    }

    [HttpDelete("notes/{noteId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteNote(Guid noteId, CancellationToken cancellationToken)
    {
        var note = await _dbContext.ClassroomNotes
            .FirstOrDefaultAsync(n => n.Id == noteId, cancellationToken);

        if (note is null)
            return NotFound();

        note.IsDeleted = true;
        note.DeletedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    public sealed record CreateLiveSessionRequest(
        string Title,
        string? Description,
        DateTime? ScheduledAt,
        bool StartImmediately = false);

    public sealed record CreateClassroomNoteRequest(
        string Title,
        string Content,
        string? FileUrl);
}
