using System.Threading.Tasks;

namespace YourNamespace.Services
{
    public interface IUserService
    {
        Task<User> ValidateCredentialsAsync(string username, string password);
    }
}
