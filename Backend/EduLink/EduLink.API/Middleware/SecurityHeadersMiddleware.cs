namespace EduLink.API.Middleware
{
    public sealed class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.TryAdd(
                    "X-Content-Type-Options",
                    "nosniff");

                context.Response.Headers.TryAdd(
                    "X-Frame-Options",
                    "DENY");

                context.Response.Headers.TryAdd(
                    "X-XSS-Protection",
                    "1; mode=block");

                context.Response.Headers.TryAdd(
                    "Referrer-Policy",
                    "strict-origin-when-cross-origin");

                context.Response.Headers.TryAdd(
                    "Permissions-Policy",
                    "camera=(), microphone=(), geolocation=()");

                context.Response.Headers.TryAdd(
                    "Content-Security-Policy",
                    "default-src 'self'; object-src 'none'; frame-ancestors 'none';");

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }

    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeadersMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}