using System.Collections.Concurrent;
using EduLink.Application.Interfaces.Realtime;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace EduLink.Infrastructure.Realtime
{
    public class RedisConnectionManager : IConnectionManager
    {
        private readonly ConcurrentDictionary<string, string> _connections = new(); // userId -> connectionId
        private readonly ILogger<RedisConnectionManager> _logger;
        private readonly ISubscriber _subscriber;

        public RedisConnectionManager(ILogger<RedisConnectionManager> logger, IConnectionMultiplexer multiplexer)
        {
            _logger = logger;
            _subscriber = multiplexer.GetSubscriber();

            // Subscribe to the broadcast channel to receive messages from other instances
            _subscriber.Subscribe(RedisChannel.Literal("edulink-broadcast"), (channel, message) =>
            {
                _logger.LogInformation("[Redis Received] {Message}", message);
                // In a full SignalR scaleout, the Redis backplane handles this automatically.
                // For this manual implementation, we just log the received broadcast.
            });
        }

        public void AddConnection(string userId, string connectionId)
        {
            _connections[userId] = connectionId;
            _logger.LogInformation("Connection added for user {UserId}: {ConnectionId}", userId, connectionId);
        }

        public void RemoveConnection(string userId)
        {
            _connections.TryRemove(userId, out _);
            _logger.LogInformation("Connection removed for user {UserId}", userId);
        }

        public string? GetConnectionId(string userId)
        {
            return _connections.TryGetValue(userId, out var connectionId) ? connectionId : null;
        }

        public IEnumerable<string> GetAllConnections()
        {
            return _connections.Values;
        }

        public void BroadcastMessage(string message)
        {
            _subscriber.Publish(RedisChannel.Literal("edulink-broadcast"), message);
            _logger.LogInformation("[Broadcast Published] " + message);
        }
    }
}
