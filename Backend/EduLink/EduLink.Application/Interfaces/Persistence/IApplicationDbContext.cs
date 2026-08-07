using EduLink.Domain.Admin.Aggregates;
using EduLink.Domain.Assessments.Aggregates;
using EduLink.Domain.Certificates.Aggregates;
using EduLink.Domain.Classrooms.Aggregates;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.Enrollments.Aggregates;
using EduLink.Domain.Files.Aggregates;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.Institutions.Aggregrates;
using EduLink.Domain.Learning.Aggregates;
using EduLink.Domain.Notifications.Aggregates;
using EduLink.Domain.Payments.Aggregates;
using EduLink.Domain.Profiles.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Application.Interfaces.Persistence
{
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get; }
        DbSet<RefreshToken> RefreshTokens { get; }

        DbSet<Course> Courses { get; }
        DbSet<Assignment> Assignments { get; }
        DbSet<Question> Questions { get; }
        DbSet<Answer> Answers { get; }
        DbSet<Submission> Submissions { get; }
        DbSet<Classroom> Classrooms { get; }
        DbSet<Notification> Notifications { get; }
        DbSet<Enrollment> Enrollments { get; }
        DbSet<Badge> Badges { get; }
        DbSet<Certificate> Certificates { get; }
        DbSet<FileAttachment> FileAttachments { get; }
        DbSet<Institution> Institutions { get; }
        DbSet<Payment> Payments { get; }
        DbSet<UserProfile> Profiles { get; }
        DbSet<UserProfileLink> ProfilesLink { get; }
        DbSet<AuditLog> AuditLogs { get; }
        DbSet<ContentFlag> ContentFlags { get; }
        DbSet<ModerationAction> ModerationActions { get; }

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}