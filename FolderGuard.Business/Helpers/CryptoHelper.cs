using System;
using System.Security.Cryptography;
using System.Text;

namespace FolderGuard.Business.Helpers
{
    /// <summary>
    /// Utilidades criptográficas: hashing con PBKDF2 y generación de sales.
    /// Responsabilidad única: solo maneja operaciones criptográficas (SOLID-S).
    /// </summary>
    public static class CryptoHelper
    {
        private const int SaltSize = 32;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        /// <summary>
        /// Genera una sal aleatoria como string Base64.
        /// </summary>
        public static string GenerateSalt()
        {
            using var rng = RandomNumberGenerator.Create();
            var saltBytes = new byte[SaltSize];
            rng.GetBytes(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// Hashea el PIN combinándolo con la sal usando PBKDF2-SHA256.
        /// </summary>
        public static string HashPin(string pin, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(
                Encoding.UTF8.GetBytes(pin),
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256);
            return Convert.ToBase64String(pbkdf2.GetBytes(HashSize));
        }

        /// <summary>
        /// Compara el PIN ingresado con el hash almacenado de forma segura (timing-safe).
        /// </summary>
        public static bool VerifyPin(string pin, string storedHash, string storedSalt)
        {
            var computedHash = HashPin(pin, storedSalt);
            return CryptographicEquals(computedHash, storedHash);
        }

        /// <summary>
        /// Comparación de strings en tiempo constante para evitar timing attacks.
        /// </summary>
        private static bool CryptographicEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            int result = 0;
            for (int i = 0; i < a.Length; i++)
                result |= a[i] ^ b[i];
            return result == 0;
        }
    }
}
