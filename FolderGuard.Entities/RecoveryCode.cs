using System;

namespace FolderGuard.Entities
{
    /// <summary>
    /// Código temporal de recuperación de contraseña enviado por email.
    /// </summary>
    public class RecoveryCode
    {
        public string ? Code { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public string ? Email { get; set; }
        /// <summary>Tiempo de vida por defecto: 15 minutos.</summary>
        public static RecoveryCode Create(string email, int lifetimeMinutes = 15)
        {
            return new RecoveryCode
            {
                Code = GenerateCode(),
                Email = email,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(lifetimeMinutes)
            };
        }

        public bool IsValid() => !IsUsed && DateTime.UtcNow < ExpiresAt;

        private static string GenerateCode()
        {
            var rng = new Random();
            return rng.Next(100000, 999999).ToString();
        }
    }

    /// <summary>
    /// Registro de intento de acceso (auditoría).
    /// </summary>
    public class AccessAttempt
    {
        public string ? FolderId { get; set; }
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
        public bool WasSuccessful { get; set; }
        public string ? Notes { get; set; }
    }
}
