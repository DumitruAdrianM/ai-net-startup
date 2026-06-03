namespace ai_net_startup;

public interface IUserService
{
    User? ValidateCredentials(string username, string password);
}

public class InMemoryUserService : IUserService
{
    private readonly Dictionary<string, string> _users = new(StringComparer.Ordinal)
    {
        // username -> password
        ["alice"] = "password123",
        ["bob"] = "secret!"
    };

    public User? ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return null;
        if (_users.TryGetValue(username, out var stored) && stored == password)
        {
            return new User(username);
        }
        return null;
    }
}
