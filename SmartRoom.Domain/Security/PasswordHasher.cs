using System;
using System.Security.Cryptography;
using System.Text;

namespace SmartRoom.Domain.Security
{
    public static class PasswordHasher
    {
        public static string Hash(string plain)
        {
            if (plain == null)
            {
                throw new ArgumentNullException("plain");
            }

            byte[] hashBytes;
            using (SHA256 sha256 = SHA256.Create())
            {
                hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plain));
            }

            StringBuilder result = new StringBuilder(hashBytes.Length * 2);
            for (int i = 0; i < hashBytes.Length; i++)
            {
                result.Append(hashBytes[i].ToString("x2"));
            }

            return result.ToString();
        }

        public static bool Verify(string plain, string hash)
        {
            if (plain == null || hash == null)
            {
                return false;
            }

            string computedHash = Hash(plain);
            if (computedHash.Length != hash.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < computedHash.Length; i++)
            {
                difference |= computedHash[i] ^ hash[i];
            }

            return difference == 0;
        }
    }
}
