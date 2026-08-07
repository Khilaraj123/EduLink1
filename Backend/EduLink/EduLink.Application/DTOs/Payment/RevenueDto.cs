namespace EduLink.Application.DTOs.Payment
{
    public sealed record RevenueDto
    {
        public decimal TotalRevenue { get; init; }
        public decimal MonthlyRevenue { get; init; }
        public int TotalTransactions { get; init; }
        public int SuccessfulTransactions { get; init; }
        public string Currency { get; init; } = "USD";
    }
}
