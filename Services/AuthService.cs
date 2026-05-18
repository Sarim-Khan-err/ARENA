using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Arena.Data;
using Arena.Data.Models;

namespace Arena.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public AuthService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<User?> AuthenticateUserAsync(string username, string password)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return null;

            var hashedPassword = HashPassword(password);

            return user.PasswordHash == hashedPassword ? user : null;
        }

        public async Task<User?> RegisterUserAsync(
            string username,
            string password,
            string fullName,
            string profession,
            int age)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            if (await context.Users.AnyAsync(u => u.Username == username))
                return null;

            var newUser = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Profession = profession,
                Age = age,
                CurrentStreak = 0,
                LastSessionDate = DateTime.UtcNow,
                CurrentArchetypeId = 5
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            return newUser;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}