using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Payments.Events;

public sealed record PaymentInitiatedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CourseId,
    Money Amount
) : IDomainEvent;