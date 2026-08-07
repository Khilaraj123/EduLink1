using EduLink.Domain.Common;
using EduLink.Domain.Profiles.Aggregates;
using EduLink.Domain.Profiles.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.UnitTest.Domain.Profiles;

public class UserProfileTests
{
    private readonly Guid _validUserId = Guid.NewGuid();
    private readonly string _validHeadline = "Software Developer";
    private readonly string _validLocation = "New York, USA";

    [Fact]
    public void Constructor_WithValidParameters_CreatesProfile()
    {
        var profile = new UserProfile(_validUserId, _validHeadline, _validLocation);

        Assert.NotNull(profile);
        Assert.Equal(_validUserId, profile.UserId);
        Assert.Equal(_validHeadline, profile.Headline);
        Assert.Equal(_validLocation, profile.Location);
    }

    [Fact]
    public void Constructor_WithEmptyUserId_ThrowsDomainException()
    {
        var exception = Assert.Throws<DomainException>(() => 
            new UserProfile(Guid.Empty, _validHeadline, _validLocation));
        Assert.Equal("User is required.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesDetailsAndRaisesEvent()
    {
        var profile = new UserProfile(_validUserId, _validHeadline, _validLocation);
        var newHeadline = "Senior Developer";
        var newLocation = "San Francisco, USA";

        profile.UpdateDetails(newHeadline, newLocation);

        Assert.Equal(newHeadline, profile.Headline);
        Assert.Equal(newLocation, profile.Location);

        var domainEvent = Assert.Single(profile.DomainEvents);
        var updatedEvent = Assert.IsType<ProfileUpdatedEvent>(domainEvent);
        Assert.Equal(profile.Id, updatedEvent.ProfileId);
        Assert.Equal(_validUserId, updatedEvent.UserId);
    }

    [Fact]
    public void AddSkill_WithValidSkill_AddsSkillAndRaisesEvent()
    {
        var profile = new UserProfile(_validUserId);
        var skill = new Skill("C#", 5);

        profile.AddSkill(skill);

        Assert.Single(profile.Skills);
        Assert.Contains(skill, profile.Skills);

        var domainEvent = Assert.Single(profile.DomainEvents);
        var addedEvent = Assert.IsType<SkillAddedEvent>(domainEvent);
        Assert.Equal(profile.Id, addedEvent.ProfileId);
        Assert.Equal(_validUserId, addedEvent.UserId);
    }

    [Fact]
    public void AddSkill_WithNullSkill_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);

        var exception = Assert.Throws<DomainException>(() => profile.AddSkill(null!));
        Assert.Equal("Skill is required.", exception.Message);
    }

    [Fact]
    public void AddSkill_WithExistingSkill_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);
        var skill = new Skill("C#", 5);
        profile.AddSkill(skill);

        var exception = Assert.Throws<DomainException>(() => profile.AddSkill(skill));
        Assert.Contains("already exists on this profile.", exception.Message);
    }

    [Fact]
    public void RemoveSkill_WithExistingSkill_RemovesSkill()
    {
        var profile = new UserProfile(_validUserId);
        var skill = new Skill("C#", 5);
        profile.AddSkill(skill);

        profile.RemoveSkill(skill);

        Assert.Empty(profile.Skills);
    }

    [Fact]
    public void RemoveSkill_WithNonExistingSkill_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);
        var skill = new Skill("C#", 5);

        var exception = Assert.Throws<DomainException>(() => profile.RemoveSkill(skill));
        Assert.Contains("not found on this profile.", exception.Message);
    }

    [Fact]
    public void AddLink_WithValidData_AddsLinkAndReturnsIt()
    {
        var profile = new UserProfile(_validUserId);
        
        var link = profile.AddLink(SocialPlatform.LinkedIn, "https://linkedin.com/in/test", 1, "LinkedIn");

        Assert.NotNull(link);
        Assert.Single(profile.Links);
        Assert.Equal(SocialPlatform.LinkedIn, link.Platform);
        Assert.Equal("https://linkedin.com/in/test", link.Url);
    }

    [Fact]
    public void AddLink_WithExistingPlatform_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);
        profile.AddLink(SocialPlatform.LinkedIn, "https://linkedin.com/in/test1", 1);

        var exception = Assert.Throws<DomainException>(() => 
            profile.AddLink(SocialPlatform.LinkedIn, "https://linkedin.com/in/test2", 2));
        Assert.Equal($"A link for {SocialPlatform.LinkedIn} already exists on this profile.", exception.Message);
    }

    [Fact]
    public void AddLink_WithExistingOrderIndex_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);
        profile.AddLink(SocialPlatform.LinkedIn, "https://linkedin.com/in/test", 1);

        var exception = Assert.Throws<DomainException>(() => 
            profile.AddLink(SocialPlatform.GitHub, "https://github.com/test", 1));
        Assert.Equal("A link with order index 1 already exists.", exception.Message);
    }

    [Fact]
    public void RemoveLink_WithExistingId_RemovesLink()
    {
        var profile = new UserProfile(_validUserId);
        var link = profile.AddLink(SocialPlatform.LinkedIn, "https://linkedin.com/in/test", 1);

        profile.RemoveLink(link.Id);

        Assert.Empty(profile.Links);
    }

    [Fact]
    public void RemoveLink_WithNonExistingId_ThrowsDomainException()
    {
        var profile = new UserProfile(_validUserId);

        var exception = Assert.Throws<DomainException>(() => profile.RemoveLink(Guid.NewGuid()));
        Assert.Equal("Link not found on this profile.", exception.Message);
    }
}
