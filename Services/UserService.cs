using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YourNamespace.Models;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace YourNamespace.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users = new List<User>
        {
            new User { Id = 1, Username = "admin", PasswordHash = Hash("adminpass") },
            new User { Id = 2, Username = "user", PasswordHash = Hash("userpass") }
        };

        public async Task<User> ValidateUserCredentialsAsync(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user != null && Verify(password, user.PasswordHash))
            {
                return user;
            }
            return null;
        }

        // Simple hash/verify functions (for demo; use proper identity in prod)
        public static string Hash(string password)
        {
            byte[] salt = Encoding.UTF8.GetBytes("staticsalt"); // For demo only
            var hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 10000, 32));
            return hashed;
        }

        public static bool Verify(string password, string hash)
        {
            return Hash(password) == hash;
        }
    }
}
