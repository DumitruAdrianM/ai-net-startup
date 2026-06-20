using System.Threading.Tasks;
using LoginApi.Models;

namespace LoginApi.Services
{
    public interface IUserService
    {
        Task<User> AuthenticateAsync(string username, string password);
    }
}
