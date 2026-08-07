namespace EduLink.Application.Interfaces.External
{
    public interface IDateTimeService
    {
        DateTime UtcNow { get; }
        DateTime NepalNow { get; }
    }
}
