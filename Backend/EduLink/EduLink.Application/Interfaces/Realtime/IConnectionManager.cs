namespace EduLink.Application.Interfaces.Realtime;

public interface IConnectionManager
{
    void AddConnection(string userId, string connectionId);
    void RemoveConnection(string userId);
    string? GetConnectionId(string userId);
    IEnumerable<string> GetAllConnections();
    void BroadcastMessage(string message);
}
