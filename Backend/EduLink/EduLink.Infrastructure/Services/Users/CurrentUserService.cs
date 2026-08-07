using EduLink.Application.Common.Models;
using EduLink.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EduLink.Infrastructure.Services.Users
{
    public sealed class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Principal =>
            _httpContextAccessor.HttpContext?.User;

        public CurrentUser User
        {
            get
            {
                if (!IsAuthenticated())
                {
                    return new CurrentUser
                    {
                        IsAuthenticated = false
                    };
                }

                return new CurrentUser
                {
                    Id = GetUserId(),
                    Email = GetEmail(),
                    FullName =
                        Principal?.FindFirstValue(ClaimTypes.Name)
                        ?? string.Empty,

                    Role =
                        Principal?.FindFirstValue(ClaimTypes.Role)
                        ?? string.Empty,

                    IsVerified =
                        bool.TryParse(
                            Principal?.FindFirstValue("is_verified"),
                            out var verified)
                            && verified,

                    IsAuthenticated = true
                };
            }
        }

        public Guid GetUserId()
        {
            var value = Principal?.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(value, out var userId))
            {
                throw new UnauthorizedAccessException(
                    "User identifier not found.");
            }

            return userId;
        }

        public string GetEmail()
        {
            return Principal?.FindFirstValue(ClaimTypes.Email)
                ?? throw new UnauthorizedAccessException(
                    "User email not found.");
        }

        public bool IsAuthenticated()
        {
            return Principal?.Identity?.IsAuthenticated ?? false;
        }

        public bool IsInRole(string role)
        {
            return Principal?.IsInRole(role) ?? false;
        }
    }
}