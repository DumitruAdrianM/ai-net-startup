using LoginApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LoginApi.Services
{
    public class UserService : IUserService
    {
        // In-memory demo user list; replace with real DB in production
        private readonly List<(string Username, string Password, int Id)> _users = new List<(string, string, int)>
        {
            ("testuser", "password123", 1)
        };

        public Task<User> AuthenticateAsync(string username, string password)
        {
            var match = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (match == default) return Task.FromResult<User>(null);
            return Task.FromResult(new User { Id = match.Id, Username = match.Username });
        }
    }
}
