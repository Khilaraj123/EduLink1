using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Payments.Events;

public sealed record PaymentFailedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CourseId,
    Money Amount,
    string Reason
) : IDomainEvent;
