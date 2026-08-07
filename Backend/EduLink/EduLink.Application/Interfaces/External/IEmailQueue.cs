namespace EduLink.Application.Interfaces.External
{
    public interface IEmailQueue
    {
        void QueueEmail(string to, string subject, string body, bool isHtml = true);
    }
}
