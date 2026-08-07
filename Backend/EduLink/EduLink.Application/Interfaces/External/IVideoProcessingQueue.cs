using System;

namespace EduLink.Application.Interfaces.External
{
    public interface IVideoProcessingQueue
    {
        void QueueVideoProcessing(Guid lessonId, string videoUrl);
    }
}
