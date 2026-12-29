using EduLink.Domain.Common;
using EduLink.Domain.Profiles.Aggregates;

namespace EduLink.UnitTest.Domain.Profiles;

public class NetworkTests
{
    [Fact]
    public void SkillEndorsement_SelfEndorse_ThrowsDomainException()
    {
        var userId = Guid.NewGuid();
        Assert.Throws<DomainException>(() => new SkillEndorsement(userId, userId, "C#"));
    }

    [Fact]
    public void SkillEndorsement_Valid_SetsProperties()
    {
        var profileId = Guid.NewGuid();
        var endorserId = Guid.NewGuid();
        var endorsement = new SkillEndorsement(profileId, endorserId, "React");

        Assert.Equal(profileId, endorsement.ProfileUserId);
        Assert.Equal(endorserId, endorsement.EndorserUserId);
        Assert.Equal("React", endorsement.SkillName);
    }

    [Fact]
    public void DirectMessage_SelfMessage_ThrowsDomainException()
    {
        var userId = Guid.NewGuid();
        Assert.Throws<DomainException>(() => new DirectMessage(userId, userId, "Hello me"));
    }

    [Fact]
    public void DirectMessage_MarkAsRead_SetsReadAt()
    {
        var msg = new DirectMessage(Guid.NewGuid(), Guid.NewGuid(), "Hello!");
        Assert.Null(msg.ReadAt);

        msg.MarkAsRead();
        Assert.NotNull(msg.ReadAt);
    }

    [Fact]
    public void ProfileProject_Valid_SetsProperties()
    {
        var project = new ProfileProject(Guid.NewGuid(), "EduLink", "Learning platform", "https://github.com/test", "C#,React");
        Assert.Equal("EduLink", project.Title);
        Assert.Equal("C#,React", project.TechTags);
    }
}
