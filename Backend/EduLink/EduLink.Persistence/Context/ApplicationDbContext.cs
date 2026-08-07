using EduLink.Application.Interfaces.Persistence;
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
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduLink.Persistence.Context
{
    public sealed class ApplicationDbContext
        : IdentityDbContext<User, IdentityRole<Guid>, Guid>, IApplicationDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Assignment> Assignments => Set<Assignment>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();
        public DbSet<Submission> Submissions => Set<Submission>();
        public DbSet<Classroom> Classrooms => Set<Classroom>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<Certificate> Certificates => Set<Certificate>();
        public DbSet<FileAttachment> FileAttachments => Set<FileAttachment>();
        public DbSet<Institution> Institutions => Set<Institution>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<UserProfile> Profiles => Set<UserProfile>();
        public DbSet<UserProfileLink> ProfilesLink => Set<UserProfileLink>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Follow> Follows => Set<Follow>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<ContentFlag> ContentFlags => Set<ContentFlag>();
        public DbSet<ModerationAction> ModerationActions => Set<ModerationAction>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply EF configurations
            builder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }
    }
}