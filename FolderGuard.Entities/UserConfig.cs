using System;

namespace FolderGuard.Entities
{
    /// <summary>
    /// Configuración global del usuario de FolderGuard.
    /// Almacena el hash del PIN y el correo de recuperación.
    /// </summary>
    public class UserConfig
    {
        public string ? PinHash { get; set; }
        public string ? PinSalt { get; set; }
        public string ? RecoveryEmail { get; set; }
        public bool IsConfigured { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastModifiedAt { get; set; }
        public int MaxFailedAttempts { get; set; } = 5;
        public int LockoutMinutes { get; set; } = 15;
        public bool AutoLockOnClose { get; set; } = true;
    }
}
