using EduLink.Domain.Common;
using EduLink.Domain.Institutions.Aggregrates;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Domain.Institutions;

public class InstitutionTests
{
    private readonly string _validName = "Test University";
    private readonly string _validDomain = "test.edu";
    private readonly Guid _validAdminId = Guid.NewGuid();
    private readonly InstitutionPlan _validPlan = InstitutionPlan.Free;
    private readonly string _validLogo = "https://example.com/logo.png";

    [Fact]
    public void Constructor_WithValidParameters_CreatesInstitution()
    {
        // Act
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan, _validLogo);

        // Assert
        Assert.NotNull(institution);
        Assert.Equal(_validName, institution.Name);
        Assert.Equal(_validDomain, institution.Domain);
        Assert.Equal(_validAdminId, institution.AdminUserId);
        Assert.Equal(_validPlan, institution.Plan);
        Assert.Equal(_validLogo, institution.LogoUrl);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ThrowsDomainException(string? invalidName)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new Institution(invalidName!, _validDomain, _validAdminId, _validPlan));
        Assert.Equal("Institution name is required.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidDomain_ThrowsDomainException(string? invalidDomain)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new Institution(_validName, invalidDomain!, _validAdminId, _validPlan));
        Assert.Equal("Institution domain is required.", exception.Message);
    }

    [Fact]
    public void Constructor_WithEmptyAdminId_ThrowsDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new Institution(_validName, _validDomain, Guid.Empty, _validPlan));
        Assert.Equal("Admin user is required.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesInstitution()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);
        var newName = "New University";
        var newLogo = "https://example.com/new.png";

        // Act
        institution.UpdateDetails(newName, newLogo);

        // Assert
        Assert.Equal(newName, institution.Name);
        Assert.Equal(newLogo, institution.LogoUrl);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateDetails_WithInvalidName_ThrowsDomainException(string? invalidName)
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            institution.UpdateDetails(invalidName!, null));
        Assert.Equal("Institution name is required.", exception.Message);
    }

    [Fact]
    public void UpdateDomain_WithValidDomain_UpdatesDomain()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);
        var newDomain = "NEW.EDU";

        // Act
        institution.UpdateDomain(newDomain);

        // Assert
        Assert.Equal("new.edu", institution.Domain);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateDomain_WithInvalidDomain_ThrowsDomainException(string? invalidDomain)
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            institution.UpdateDomain(invalidDomain!));
        Assert.Equal("Institution domain is required.", exception.Message);
    }

    [Fact]
    public void ChangePlan_WithNewPlan_UpdatesPlan()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, InstitutionPlan.Free);

        // Act
        institution.ChangePlan(InstitutionPlan.Pro);

        // Assert
        Assert.Equal(InstitutionPlan.Pro, institution.Plan);
    }

    [Fact]
    public void ChangePlan_WithSamePlan_ThrowsDomainException()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, InstitutionPlan.Free);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            institution.ChangePlan(InstitutionPlan.Free));
        Assert.Equal("Institution is already on the Free plan.", exception.Message);
    }

    [Fact]
    public void TransferAdmin_WithNewAdmin_UpdatesAdmin()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);
        var newAdminId = Guid.NewGuid();

        // Act
        institution.TransferAdmin(newAdminId);

        // Assert
        Assert.Equal(newAdminId, institution.AdminUserId);
    }

    [Fact]
    public void TransferAdmin_WithEmptyAdminId_ThrowsDomainException()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            institution.TransferAdmin(Guid.Empty));
        Assert.Equal("New admin user is required.", exception.Message);
    }

    [Fact]
    public void TransferAdmin_WithSameAdminId_ThrowsDomainException()
    {
        // Arrange
        var institution = new Institution(_validName, _validDomain, _validAdminId, _validPlan);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            institution.TransferAdmin(_validAdminId));
        Assert.Equal("User is already the admin of this institution.", exception.Message);
    }
}
