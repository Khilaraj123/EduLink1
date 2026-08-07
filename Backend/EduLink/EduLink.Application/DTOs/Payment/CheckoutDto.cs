namespace EduLink.Application.DTOs.Payment
{
    public sealed record CheckoutDto
    {
        public Guid UserId { get; init; }
        public Guid CourseId { get; init; }
        public decimal Amount { get; init; }
        public string Currency { get; init; } = "USD";
        public string SuccessUrl { get; init; } = string.Empty;
        public string CancelUrl { get; init; } = string.Empty;
    }
}
