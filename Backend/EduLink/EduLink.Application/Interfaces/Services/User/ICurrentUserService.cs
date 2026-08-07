using EduLink.Application.Common.Models;

namespace EduLink.Application.Interfaces.Services.User
{
    public interface ICurrentUserService
    {
        CurrentUser User { get; }
        Guid GetUserId();
        string GetEmail();
        bool IsAuthenticated();
        bool IsInRole(string role);
    }
}
