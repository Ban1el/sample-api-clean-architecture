using SampleApi.Application.Interfaces.Services;

namespace SampleApi.Infrastructure.Service
{
    public class BcryptPasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12;

        public string HashPassword(string plainTextPassword)
        {
            return BCrypt.Net.BCrypt.HashPassword(plainTextPassword, workFactor: WorkFactor);
        }

        public bool VerifyPassword(string plainTextPassword, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(plainTextPassword, passwordHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }
    }
}
