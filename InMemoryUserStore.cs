using System.Collections.Concurrent;

namespace ai_net_startup;

public static class InMemoryUserStore
{
    // Simple in-memory user store for demo/login purposes
    private static readonly ConcurrentDictionary<string, string> _users = new(new[]
    {
        new KeyValuePair<string, string>("alice", "Password123!"),
        new KeyValuePair<string, string>("bob", "S3cur3P@ss!")
    });

    public static bool ValidateCredentials(string username, string password)
        => _users.TryGetValue(username, out var stored) && stored == password;
}
