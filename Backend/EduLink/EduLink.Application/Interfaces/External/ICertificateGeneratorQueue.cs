using System;

namespace EduLink.Application.Interfaces.External
{
    public interface ICertificateGeneratorQueue
    {
        void QueueCertificateGeneration(Guid userId, Guid courseId);
    }
}
