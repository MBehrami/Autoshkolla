using System;
using System.Security.Cryptography;
using System.Text;
namespace AdminApi.Models.Helper
{
    public class PasswordHasher
    {
        public static string GenerateSalt(int size = 16)
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(size));
        }

        public static string HashPassword(string password, string salt, int iterations = 10000, int hashSize = 32)
        {
            var saltBytes = Convert.FromBase64String(salt);
            var hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, iterations, HashAlgorithmName.SHA256, hashSize);
            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string password, string salt, string hashedPassword, int iterations = 10000, int hashSize = 32)
        {
            if (string.IsNullOrEmpty(salt) || string.IsNullOrEmpty(hashedPassword))
                return false;

            var hashToVerify = HashPassword(password, salt, iterations, hashSize);

            // Constant-time comparison to avoid leaking information through timing.
            try
            {
                var a = Convert.FromBase64String(hashToVerify);
                var b = Convert.FromBase64String(hashedPassword);
                return CryptographicOperations.FixedTimeEquals(a, b);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }

}

