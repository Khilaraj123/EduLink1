using System.Collections.Concurrent;
using System.Net;

namespace EduLink.API.Middleware
{
    public sealed class RateLimitingMiddleware(RequestDelegate next)
    {
        private static readonly ConcurrentDictionary<string, ClientRequestInfo>
            Requests = new();

        private const int REQUEST_LIMIT = 100;
        private static readonly TimeSpan WINDOW = TimeSpan.FromMinutes(1);

        public async Task Invoke(HttpContext context)
        {
            var ipAddress = context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown";

            var client = Requests.GetOrAdd(
                ipAddress,
                _ => new ClientRequestInfo());

            lock (client)
            {
                if (DateTime.UtcNow - client.WindowStart > WINDOW)
                {
                    client.RequestCount = 0;
                    client.WindowStart = DateTime.UtcNow;
                }

                client.RequestCount++;
            }

            if (client.RequestCount > REQUEST_LIMIT)
            {
                context.Response.StatusCode =
                    (int)HttpStatusCode.TooManyRequests;

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    Success = false,
                    Message = "Too many requests. Please try again later."
                });

                return;
            }

            await next(context);
        }

        private sealed class ClientRequestInfo
        {
            public int RequestCount { get; set; }
            public DateTime WindowStart { get; set; }
                = DateTime.UtcNow;
        }
    }

    public static class RateLimitingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRateLimitingMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RateLimitingMiddleware>();
        }
    }
}