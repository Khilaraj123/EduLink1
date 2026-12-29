using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace EduLink.API.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeRoleAttribute : TypeFilterAttribute
    {
        public AuthorizeRoleAttribute(params string[] roles) : base(typeof(AuthorizeRoleFilter))
        {
            Arguments = new object[] { roles };
        }
    }

    public class AuthorizeRoleFilter : IAsyncAuthorizationFilter
    {
        private readonly string[] _roles;

        public AuthorizeRoleFilter(string[] roles)
        {
            _roles = roles;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (user.Identity == null || !user.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized: Authentication is required" });
                return;
            }

            var hasRequiredRole = _roles.Any(role =>
                user.IsInRole(role) ||
                user.FindAll(ClaimTypes.Role).Any(c => string.Equals(c.Value, role, StringComparison.OrdinalIgnoreCase)));

            if (!hasRequiredRole)
            {
                context.Result = new ObjectResult(new { message = "Forbidden: You do not have permission to access this resource" })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
