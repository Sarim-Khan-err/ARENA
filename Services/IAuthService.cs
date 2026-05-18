using Arena.Data.Models;

namespace Arena.Services
{
    public interface IAuthService
    {
        Task<User?> AuthenticateUserAsync(string username, string password);
        Task<User?> RegisterUserAsync(string username, string password, string fullName, string profession, int age);
    }
}