using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Common;

namespace EduLink.UnitTest.Domain.Classrooms;

public class ClassroomTests
{
    private readonly string _validName = "Math 101";
    private readonly string _validInviteCode = "MATH101-2023";
    private readonly Guid _validInstructorId = Guid.NewGuid();

    [Fact]
    public void Constructor_WithValidParameters_CreatesClassroom()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);

        Assert.NotNull(classroom);
        Assert.Equal(_validName, classroom.Name);
        Assert.Equal(_validInviteCode, classroom.InviteCode);
        Assert.Equal(_validInstructorId, classroom.InstructorId);
        Assert.True(classroom.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ThrowsDomainException(string? invalidName)
    {
        var exception = Assert.Throws<DomainException>(() => 
            new Classroom(invalidName!, _validInviteCode, _validInstructorId));
        Assert.Equal("Classroom name is required.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidInviteCode_ThrowsDomainException(string? invalidInviteCode)
    {
        var exception = Assert.Throws<DomainException>(() => 
            new Classroom(_validName, invalidInviteCode!, _validInstructorId));
        Assert.Equal("Invite code is required.", exception.Message);
    }

    [Fact]
    public void Constructor_WithEmptyInstructorId_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() => 
            new Classroom(_validName, _validInviteCode, Guid.Empty));
        Assert.Equal("Instructor is required.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesDetails()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        var newName = "Math 102";
        var newDescription = "Advanced Math";

        classroom.UpdateDetails(newName, newDescription);

        Assert.Equal(newName, classroom.Name);
        Assert.Equal(newDescription, classroom.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateDetails_WithInvalidName_ThrowsDomainException(string? invalidName)
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);

        var exception = Assert.Throws<DomainException>(() => 
            classroom.UpdateDetails(invalidName!, "Desc"));
        Assert.Equal("Classroom name is required.", exception.Message);
    }

    [Fact]
    public void Deactivate_WhenActive_SetsIsActiveToFalse()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        
        classroom.Deactivate();

        Assert.False(classroom.IsActive);
    }

    [Fact]
    public void Deactivate_WhenAlreadyInactive_ThrowsDomainException()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        classroom.Deactivate();

        var exception = Assert.Throws<DomainException>(() => classroom.Deactivate());
        Assert.Equal("Classroom is already inactive.", exception.Message);
    }

    [Fact]
    public void Activate_WhenInactive_SetsIsActiveToTrue()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        classroom.Deactivate();

        classroom.Activate();

        Assert.True(classroom.IsActive);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_ThrowsDomainException()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);

        var exception = Assert.Throws<DomainException>(() => classroom.Activate());
        Assert.Equal("Classroom is already active.", exception.Message);
    }

    [Fact]
    public void ScheduleSession_WhenActiveAndFutureDate_AddsSession()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        var futureDate = DateTime.UtcNow.AddDays(1);

        var session = classroom.ScheduleSession(futureDate);

        Assert.NotNull(session);
        Assert.Single(classroom.LiveSessions);
        Assert.Equal(futureDate, session.ScheduledAt);
    }

    [Fact]
    public void ScheduleSession_WhenInactive_ThrowsDomainException()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        classroom.Deactivate();
        var futureDate = DateTime.UtcNow.AddDays(1);

        var exception = Assert.Throws<DomainException>(() => classroom.ScheduleSession(futureDate));
        Assert.Equal("Cannot schedule a session in an inactive classroom.", exception.Message);
    }

    [Fact]
    public void ScheduleSession_WithPastDate_ThrowsDomainException()
    {
        var classroom = new Classroom(_validName, _validInviteCode, _validInstructorId);
        var pastDate = DateTime.UtcNow.AddDays(-1);

        var exception = Assert.Throws<DomainException>(() => classroom.ScheduleSession(pastDate));
        Assert.Equal("Session must be scheduled in the future.", exception.Message);
    }
}
