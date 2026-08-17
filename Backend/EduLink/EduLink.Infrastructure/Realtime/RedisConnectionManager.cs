using System.Collections.Concurrent;
using EduLink.Application.Interfaces.Realtime;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Realtime
{
    public class RedisConnectionManager : IConnectionManager
    {
        private readonly ConcurrentDictionary<string, string> _connections = new(); // userId -> connectionId
        private readonly ILogger<RedisConnectionManager> _logger;

        public RedisConnectionManager(ILogger<RedisConnectionManager> logger)
        {
            _logger = logger;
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

        // In a real Redis implementation, you would use pub/sub to broadcast
        public void BroadcastMessage(string message)
        {
            // TODO: Implement Redis Pub/Sub for cross-server broadcasting
            _logger.LogInformation("[Broadcast] " + message);
        }
    }
}
