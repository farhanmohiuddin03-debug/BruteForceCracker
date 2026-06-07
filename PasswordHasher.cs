using System;
using System.Security.Cryptography;
using System.Text;

namespace BruteForceCracker
{
    public static class PasswordHasher
    {
        // Constant static salt as required
        private const string Salt = "5up3rS@lt!2024#Static";

        public static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                string saltedPassword = password + Salt;
                byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        public static bool Verify(string candidate, string targetHash)
        {
            return ComputeHash(candidate).Equals(targetHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}