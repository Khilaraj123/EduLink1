using EduLink.Domain.Common;
using EduLink.Domain.Payments.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Payments.Aggregates;

public class Payment : AuditableEntity
{
    private Payment(){}

    public Payment(
        Guid userId,
        Guid courseId,
        Money amount,
        string gatewayTransactionId)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (courseId == Guid.Empty)
            throw new DomainException("Course is required.");

        if (amount is null)
            throw new DomainException("Amount is required.");

        if (amount.Amount <= 0)
            throw new DomainException("Payment amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(gatewayTransactionId))
            throw new DomainException("Gateway transaction ID is required.");

        UserId = userId;
        CourseId = courseId;
        Amount = amount;
        GatewayTransactionId = gatewayTransactionId;
        Status = PaymentStatus.Pending;

        AddDomainEvent(new PaymentInitiatedEvent(Id, UserId, CourseId, Amount));
    }

    public Guid UserId { get; private set; }
    public Guid CourseId { get; private set; }
    public Money Amount { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string GatewayTransactionId { get; private set; } = default!;
    public DateTime? CompletedAt { get; private set; }
    public DateTime? FailedAt { get; private set; }
    public DateTime? RefundedAt { get; private set; }
    public string? FailureReason { get; private set; }

    public bool IsSuccessful => Status == PaymentStatus.Completed;
    public bool IsRefundable => Status == PaymentStatus.Completed && RefundedAt is null;

    public void Complete()
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Cannot complete a payment that is {Status}.");

        Status = PaymentStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        AddDomainEvent(new PaymentCompletedEvent(Id, UserId, CourseId, Amount));
    }

    public void Fail(string reason)
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException($"Cannot fail a payment that is {Status}.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Failure reason is required.");

        Status = PaymentStatus.Failed;
        FailedAt = DateTime.UtcNow;
        FailureReason = reason;

        AddDomainEvent(new PaymentFailedEvent(Id, UserId, CourseId, Amount, reason));
    }

    public void Refund()
    {
        if (!IsRefundable)
            throw new DomainException("Payment is not eligible for a refund.");

        Status = PaymentStatus.Refunded;
        RefundedAt = DateTime.UtcNow;

        AddDomainEvent(new PaymentRefundedEvent(Id, UserId, CourseId, Amount));
    }
}