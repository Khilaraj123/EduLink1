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
        DbSet<Quiz> Quizzes { get; }
        DbSet<QuizAttempt> QuizAttempts { get; }
        DbSet<Assignment> Assignments { get; }
        DbSet<RubricCriterion> RubricCriteria { get; }
        DbSet<SubmissionCriterionScore> SubmissionCriterionScores { get; }
        DbSet<Question> Questions { get; }
        DbSet<CommunityGroup> Communities { get; }
        DbSet<CommunityMember> CommunityMembers { get; }
        DbSet<Answer> Answers { get; }
        DbSet<Vote> Votes { get; }
        DbSet<Comment> Comments { get; }
        DbSet<ReputationTransaction> ReputationTransactions { get; }
        DbSet<Submission> Submissions { get; }
        DbSet<Classroom> Classrooms { get; }
        DbSet<ClassroomMember> ClassroomMembers { get; }
        DbSet<ClassroomAnnouncement> ClassroomAnnouncements { get; }
        DbSet<LiveSession> LiveSessions { get; }
        DbSet<SessionAttendance> SessionAttendances { get; }
        DbSet<ClassroomNote> ClassroomNotes { get; }
        DbSet<Notification> Notifications { get; }
        DbSet<Enrollment> Enrollments { get; }
        DbSet<Badge> Badges { get; }
        DbSet<Certificate> Certificates { get; }
        DbSet<FileAttachment> FileAttachments { get; }
        DbSet<Institution> Institutions { get; }
        DbSet<InstitutionMember> InstitutionMembers { get; }
        DbSet<Cohort> Cohorts { get; }
        DbSet<CohortMember> CohortMembers { get; }
        DbSet<Payment> Payments { get; }
        DbSet<Coupon> Coupons { get; }
        DbSet<WishlistItem> WishlistItems { get; }
        DbSet<LearningPath> LearningPaths { get; }
        DbSet<InstructorPayout> InstructorPayouts { get; }
        DbSet<UserProfile> Profiles { get; }
        DbSet<UserProfileLink> ProfilesLink { get; }
        DbSet<ProfileProject> ProfileProjects { get; }
        DbSet<SkillEndorsement> SkillEndorsements { get; }
        DbSet<DirectMessage> DirectMessages { get; }
        DbSet<AuditLog> AuditLogs { get; }
        DbSet<ContentFlag> ContentFlags { get; }
        DbSet<ModerationAction> ModerationActions { get; }

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}