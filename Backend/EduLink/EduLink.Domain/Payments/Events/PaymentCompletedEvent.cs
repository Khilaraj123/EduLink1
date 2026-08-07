using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Payments.Events;

public sealed record PaymentCompletedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CourseId,
    Money Amount
) : IDomainEvent;