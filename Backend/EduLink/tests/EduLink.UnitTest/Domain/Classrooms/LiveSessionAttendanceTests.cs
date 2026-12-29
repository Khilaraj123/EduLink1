using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Common;

namespace EduLink.UnitTest.Domain.Classrooms;

public class LiveSessionAttendanceTests
{
    [Fact]
    public void ScheduleSession_StartImmediately_SetsLiveAndGeneratesMeetingRoomId()
    {
        var classroom = new Classroom("Physics 101", "PHY101", Guid.NewGuid());

        var session = classroom.ScheduleSession(DateTime.UtcNow, "Optics Lecture", "Wave optics", startImmediately: true);

        Assert.NotNull(session.StartedAt);
        Assert.Null(session.EndedAt);
        Assert.StartsWith("edulink-", session.MeetingRoomId);
        Assert.Equal("Optics Lecture", session.Title);
    }

    [Fact]
    public void RecordJoin_PreventsDuplicateAttendanceAndTracksCount()
    {
        var classroom = new Classroom("Math", "MTH101", Guid.NewGuid());
        var session = classroom.ScheduleSession(DateTime.UtcNow, "Calculus", null, startImmediately: true);
        var studentId = Guid.NewGuid();

        var first = session.RecordJoin(studentId);
        var second = session.RecordJoin(studentId);

        Assert.Same(first, second);
        Assert.Equal(1, session.AttendeeCount);
        Assert.Single(session.AttendanceRecords);
    }

    [Fact]
    public void RecordLeave_SetsLeftAtAndComputesNonNegativeDuration()
    {
        var classroom = new Classroom("CS", "CS101", Guid.NewGuid());
        var session = classroom.ScheduleSession(DateTime.UtcNow, "Algorithms", null, startImmediately: true);
        var studentId = Guid.NewGuid();

        var record = session.RecordJoin(studentId);
        session.RecordLeave(studentId);

        Assert.NotNull(record.LeftAt);
        Assert.True(record.DurationSeconds >= 0);
    }

    [Fact]
    public void RecordJoin_BeforeStart_ThrowsDomainException()
    {
        var classroom = new Classroom("Bio", "BIO101", Guid.NewGuid());
        var session = classroom.ScheduleSession(DateTime.UtcNow.AddHours(2), "Genetics");

        Assert.Throws<DomainException>(() => session.RecordJoin(Guid.NewGuid()));
    }

    [Fact]
    public void ClassroomNote_ValidInputs_CreatesAndUpdates()
    {
        var note = new ClassroomNote(Guid.NewGuid(), Guid.NewGuid(), "Week 1 Notes", "Intro content", "https://example.com/notes.pdf");

        note.Update("Week 1 Revised", "Updated content");

        Assert.Equal("Week 1 Revised", note.Title);
        Assert.Equal("Updated content", note.Content);
        Assert.Null(note.FileUrl);
    }
}
