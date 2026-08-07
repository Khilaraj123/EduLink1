namespace EduLink.Application.DTOs.Payment
{
    public sealed record PaymentDto
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public Guid CourseId { get; init; }
        public decimal Amount { get; init; }
        public string Currency { get; init; } = "USD";
        public string Status { get; init; } = string.Empty;
        public string GatewayTransactionId { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
    }
}
