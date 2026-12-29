using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.External.Authentication;
using EduLink.Application.Interfaces.Services;
using EduLink.Application.Interfaces.Services.Assignment;
using EduLink.Application.Interfaces.Services.Certificate;
using EduLink.Application.Interfaces.Services.Community;
using EduLink.Application.Interfaces.Services.Course;
using EduLink.Application.Interfaces.Services.Notifications;
using EduLink.Application.Interfaces.Services.Payments;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Infrastructure.BackgroundJobs;
using EduLink.Infrastructure.Realtime;
using EduLink.Infrastructure.Services.Admin;
using StackExchange.Redis;
using EduLink.Infrastructure.Services.Assignments;
using EduLink.Infrastructure.Services.Authentication;
using EduLink.Infrastructure.Services.Certificates;
using EduLink.Infrastructure.Services.Classroom;
using EduLink.Infrastructure.Services.Community;
using EduLink.Infrastructure.Services.Courses;
using EduLink.Infrastructure.Services.Notifications;
using EduLink.Infrastructure.Services.Payments;
using EduLink.Infrastructure.Services.Users;
using EduLink.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduLink.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<ITokenService, RefreshTokenService>();

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IReviewService, ReviewService>();

            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<ISubmissionService, SubmissionService>();

            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IAnswerService, AnswerService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IReputationService, ReputationService>();

            services.AddScoped<ICertificateService, CertificateService>();
            services.AddScoped<IPdfCertificateService, PdfCertificateService>();
            services.AddScoped<IBadgeService, BadgeService>();


            services.AddScoped<IClassroomService, ClassroomService>();
            services.AddScoped<ICurriculumService, CurriculumService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IFollowService, FollowService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IEmailNotificationService, EmailNotificationService>();
            services.AddScoped<ISignalRNotifier, SignalRNotifier>();

            var redisConfiguration = configuration.GetConnectionString("Redis") ?? "localhost:6379";
            services.AddSingleton<IConnectionMultiplexer>(sp => 
                ConnectionMultiplexer.Connect(redisConfiguration));
            services.AddScoped<IAdminService, AdminService>();

            // Mock Payment Services
            services.AddScoped<IStripeService, StripeService>();
            services.AddScoped<IKhaltiService, KhaltiService>();
            services.AddScoped<IEsewaService, EsewaService>();

            // Background Jobs & Queues
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            services.AddScoped<IEmailQueue, EmailQueueJob>();
            services.AddScoped<IVideoProcessingQueue, VideoProcessingJob>();
            services.AddScoped<ICertificateGeneratorQueue, CertificateGeneratorJob>();

            return services;
        }
    }
}
