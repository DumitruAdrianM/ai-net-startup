using System.Threading.Tasks;
using YourNamespace.Models;

namespace YourNamespace.Services
{
    public interface IUserService
    {
        Task<User> ValidateUserCredentialsAsync(string username, string password);
    }
}
