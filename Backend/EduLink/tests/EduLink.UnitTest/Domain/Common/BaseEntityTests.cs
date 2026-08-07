using EduLink.Domain.Common;

namespace EduLink.UnitTest.Domain.Common;

public class BaseEntityTests
{
    [Fact]
    public void NewEntity_HasGeneratedGuidId()
    {
        var entity = new TestEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void TwoNewEntities_HaveDifferentIds()
    {
        var a = new TestEntity();
        var b = new TestEntity();

        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void AddDomainEvent_StoresEvent()
    {
        var entity = new TestEntity();
        var domainEvent = new TestDomainEvent();

        entity.AddDomainEvent(domainEvent);

        var single = Assert.Single(entity.DomainEvents);
        Assert.Same(domainEvent, single);
    }

    [Fact]
    public void RemoveDomainEvent_RemovesStoredEvent()
    {
        var entity = new TestEntity();
        var first = new TestDomainEvent();
        var second = new TestDomainEvent();
        entity.AddDomainEvent(first);
        entity.AddDomainEvent(second);

        entity.RemoveDomainEvent(first);

        var single = Assert.Single(entity.DomainEvents);
        Assert.Same(second, single);
    }

    [Fact]
    public void ClearDomainEvents_RemovesAllEvents()
    {
        var entity = new TestEntity();
        entity.AddDomainEvent(new TestDomainEvent());
        entity.AddDomainEvent(new TestDomainEvent());

        entity.ClearDomainEvents();

        Assert.Empty(entity.DomainEvents);
    }

    [Fact]
    public void AddDomainEvent_DoesNotMutateExistingCollection()
    {
        var entity = new TestEntity();
        entity.AddDomainEvent(new TestDomainEvent());
        var snapshot = entity.DomainEvents;

        entity.AddDomainEvent(new TestDomainEvent());

        Assert.NotSame(snapshot, entity.DomainEvents);
    }
}

public class AuditableEntityTests
{
    [Fact]
    public void NewEntity_HasCreatedAtSetAndNoUpdateAudit()
    {
        var entity = new TestAuditableEntity();

        Assert.True((DateTime.UtcNow - entity.CreatedAt).TotalSeconds < 10);
        Assert.Null(entity.UpdatedAt);
        Assert.Null(entity.CreatedBy);
        Assert.Null(entity.UpdatedBy);
    }

    [Fact]
    public void MarkUpdated_SetsUpdatedAtAndUpdatedBy()
    {
        var entity = new TestAuditableEntity();
        var userId = Guid.NewGuid();

        entity.MarkUpdated(userId);

        Assert.NotNull(entity.UpdatedAt);
        Assert.Equal(userId, entity.UpdatedBy);
    }

    [Fact]
    public void MarkUpdated_WithoutUser_SetsUpdatedAtOnly()
    {
        var entity = new TestAuditableEntity();

        entity.MarkUpdated();

        Assert.NotNull(entity.UpdatedAt);
        Assert.Null(entity.UpdatedBy);
    }

    [Fact]
    public void MarkUpdated_SetsUpdatedAtToCurrentTime()
    {
        var entity = new TestAuditableEntity();
        var before = DateTime.UtcNow;

        entity.MarkUpdated();

        Assert.True(entity.UpdatedAt >= before);
        Assert.True((DateTime.UtcNow - entity.UpdatedAt!.Value).TotalSeconds < 10);
    }
}

public class DomainEventTests
{
    [Fact]
    public void DomainEvent_SetsOccurredOnAtConstruction()
    {
        var domainEvent = new TestDomainEvent();

        Assert.True((DateTime.UtcNow - domainEvent.OccurredOn).TotalSeconds < 10);
    }
}

public class DomainExceptionTests
{
    [Fact]
    public void MessageConstructor_SetsMessage()
    {
        var ex = new DomainException("Invalid operation.");

        Assert.Equal("Invalid operation.", ex.Message);
    }

    [Fact]
    public void MessageAndInnerConstructor_SetsInnerException()
    {
        var inner = new Exception("inner");

        var ex = new DomainException("Invalid operation.", inner);

        Assert.Same(inner, ex.InnerException);
    }
}

public sealed class TestEntity : BaseEntity
{
}

public sealed class TestAuditableEntity : AuditableEntity
{
}

public sealed record TestDomainEvent : DomainEvent, IDomainEvent
{
}
