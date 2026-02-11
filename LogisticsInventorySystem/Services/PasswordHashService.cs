using System.Security.Cryptography;
using System.Text;

namespace LogisticsInventorySystem.Services
{
    /// <summary>
    /// Service for password hashing and verification.
    /// </summary>
    public interface IPasswordHashService
    {
        /// <summary>
        /// Hashes a plaintext password.
        /// </summary>
        /// <param name="password">Plaintext password.</param>
        /// <returns>Hashed password.</returns>
        string HashPassword(string password);

        /// <summary>
        /// Verifies a plaintext password against a hash.
        /// </summary>
        /// <param name="password">Plaintext password.</param>
        /// <param name="hash">Password hash.</param>
        /// <returns>True if password matches hash; otherwise false.</returns>
        bool VerifyPassword(string password, string hash);
    }

    /// <summary>
    /// Password hashing service using PBKDF2.
    /// </summary>
    public class PasswordHashService : IPasswordHashService
    {
        private const int SaltSize = 128 / 8; // 128 bits
        private const int KeySize = 256 / 8; // 256 bits
        private const int Iterations = 10000;
        private readonly HashAlgorithmName _hashAlgorithmName = HashAlgorithmName.SHA256;

        public string HashPassword(string password)
        {
            using (var salt = new Rfc2898DeriveBytes(password, SaltSize, Iterations, _hashAlgorithmName))
            {
                var key = salt.GetBytes(KeySize);
                var hash = new byte[SaltSize + KeySize];

                Buffer.BlockCopy(salt.Salt, 0, hash, 0, SaltSize);
                Buffer.BlockCopy(key, 0, hash, SaltSize, KeySize);

                return Convert.ToBase64String(hash);
            }
        }

        public bool VerifyPassword(string password, string hash)
        {
            try
            {
                var hashBytes = Convert.FromBase64String(hash);
                var salt = new byte[SaltSize];

                Buffer.BlockCopy(hashBytes, 0, salt, 0, SaltSize);

                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, _hashAlgorithmName);
                var key = pbkdf2.GetBytes(KeySize);

                for (int i = 0; i < KeySize; i++)
                {
                    if (hashBytes[i + SaltSize] != key[i])
                        return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
