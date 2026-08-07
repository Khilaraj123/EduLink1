namespace EduLink.Application.DTOs.Admin;

public sealed record AdminDashboardDto
{
    public UserSummaryDto Users { get; init; } = new();
    public CourseSummaryDto Courses { get; init; } = new();
    public EnrollmentSummaryDto Enrollments { get; init; } = new();
    public RevenueSummaryDto Revenue { get; init; } = new();
    public IReadOnlyCollection<RecentActivityDto> RecentActivities { get; init; } = [];
}

public sealed record UserSummaryDto
{
    public int Total { get; init; }
    public int Active { get; init; }
    public int Inactive { get; init; }
    public int Verified { get; init; }
    public int Students { get; init; }
    public int Instructors { get; init; }
    public int Admins { get; init; }
}

public sealed record CourseSummaryDto
{
    public int Total { get; init; }
    public int Published { get; init; }
    public int Draft { get; init; }
    public int Archived { get; init; }
}

public sealed record EnrollmentSummaryDto
{
    public int Total { get; init; }
    public int Completed { get; init; }
    public int InProgress { get; init; }
    public double AverageProgress { get; init; }
}

public sealed record RevenueSummaryDto
{
    public decimal TotalRevenue { get; init; }
    public decimal MonthlyRevenue { get; init; }
    public int TotalTransactions { get; init; }
    public string Currency { get; init; } = "USD";
}

public sealed record RecentActivityDto
{
    public DateTime Timestamp { get; init; }
    public string Action { get; init; } = string.Empty;
    public string EntityType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? PerformedBy { get; init; }
}
