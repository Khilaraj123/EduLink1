using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EduLink.Application.Interfaces.External;
using EduLink.Application.Interfaces.Persistence.Repositories;
using EduLink.Application.Interfaces.Persistence;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.BackgroundJobs
{
    public class VideoProcessingJob : IVideoProcessingQueue
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<VideoProcessingJob> _logger;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public VideoProcessingJob(IServiceScopeFactory scopeFactory, ILogger<VideoProcessingJob> logger, IBackgroundJobClient backgroundJobClient)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _backgroundJobClient = backgroundJobClient;
        }

        public void QueueVideoProcessing(Guid lessonId, string videoUrl)
        {
            _backgroundJobClient.Enqueue(() => ProcessVideoAsync(lessonId, videoUrl, CancellationToken.None));
            _logger.LogInformation("Video processing for lesson {LessonId} enqueued successfully via Hangfire", lessonId);
        }

        [AutomaticRetry(Attempts = 3)]
        public async Task ProcessVideoAsync(Guid lessonId, string videoUrl, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting video processing for lesson {LessonId}. Source: {Url}", lessonId, videoUrl);

            // Simulate transcoding process in steps
            for (int progress = 25; progress <= 100; progress += 25)
            {
                await Task.Delay(1500, cancellationToken); // Wait 1.5s per step
                _logger.LogInformation("Processing video for lesson {LessonId}: {Percent}% complete...", lessonId, progress);
            }

            // Process complete, update database in scoped context
            using (var scope = _scopeFactory.CreateScope())
            {
                var courseRepository = scope.ServiceProvider.GetRequiredService<ICourseRepository>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var course = await courseRepository.GetByLessonIdAsync(lessonId, cancellationToken);
                if (course != null)
                {
                    var lesson = course.Sections
                        .SelectMany(s => s.Lessons)
                        .FirstOrDefault(l => l.Id == lessonId);

                    if (lesson != null)
                    {
                        string processedUrl;
                        if (videoUrl.EndsWith("-processed.mp4", StringComparison.OrdinalIgnoreCase))
                        {
                            processedUrl = videoUrl;
                        }
                        else if (videoUrl.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
                        {
                            processedUrl = $"{videoUrl[..^4]}-processed.mp4";
                        }
                        else
                        {
                            processedUrl = $"{videoUrl}-processed.mp4";
                        }
                        lesson.UpdateContent(lesson.Content, processedUrl);
                        await unitOfWork.SaveChangesAsync(cancellationToken);

                        _logger.LogInformation("Successfully updated lesson {LessonId} with processed video URL: {Url}", lessonId, processedUrl);
                    }
                    else
                    {
                        _logger.LogWarning("Lesson {LessonId} not found in the retrieved course sections.", lessonId);
                    }
                }
                else
                {
                    _logger.LogWarning("Course containing lesson {LessonId} was not found.", lessonId);
                }
            }
        }
    }
}
