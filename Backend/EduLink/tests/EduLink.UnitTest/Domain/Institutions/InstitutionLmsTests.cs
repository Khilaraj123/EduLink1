using EduLink.Domain.Common;
using EduLink.Domain.Institutions.Aggregrates;

namespace EduLink.UnitTest.Domain.Institutions;

public class InstitutionLmsTests
{
    [Fact]
    public void InstitutionMember_ChangeRole_UpdatesRole()
    {
        var member = new InstitutionMember(Guid.NewGuid(), Guid.NewGuid(), InstitutionRole.Learner);

        member.ChangeRole(InstitutionRole.Instructor);

        Assert.Equal(InstitutionRole.Instructor, member.Role);
    }

    [Fact]
    public void Cohort_AddAndRemoveMember_UpdatesCollectionAndRejectsDuplicates()
    {
        var cohort = new Cohort(Guid.NewGuid(), "Fall 2026 Engineering", "CS cohort");
        var userId = Guid.NewGuid();

        cohort.AddMember(userId);
        Assert.Single(cohort.Members);

        Assert.Throws<DomainException>(() => cohort.AddMember(userId));

        cohort.RemoveMember(userId);
        Assert.Empty(cohort.Members);
    }

    [Fact]
    public void Cohort_BlankName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new Cohort(Guid.NewGuid(), "  "));
    }
}
