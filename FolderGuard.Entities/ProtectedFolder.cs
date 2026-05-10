using System;

namespace FolderGuard.Entities
{
    /// <summary>
    /// Representa una carpeta protegida con su configuración de acceso y estado de seguridad.
    /// </summary>
    public class ProtectedFolder
    {
        /// <summary> Identificador único de la carpeta protegida. </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();

        /// <summary> Ruta absoluta en el sistema de archivos. </summary>
        public string FolderPath { get; set; } = string.Empty;

        /// <summary> Nombre amigable para mostrar en la interfaz. </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary> Indica si la carpeta está lógicamente bloqueada en la aplicación. </summary>
        public bool IsLocked { get; set; } = true;

        /// <summary> Fecha y hora de registro de la carpeta. </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary> Última fecha y hora en que se accedió exitosamente a la carpeta. </summary>
        public DateTime? LastAccessedAt { get; set; }

        /// <summary> Contador de intentos de acceso fallidos consecutivos. </summary>
        public int FailedAttempts { get; set; } = 0;

        /// <summary> Indica si la carpeta tiene un bloqueo temporal por demasiados intentos fallidos. </summary>
        public bool IsBlocked { get; set; } = false;

        /// <summary> Fecha y hora hasta la cual la carpeta permanecerá bloqueada temporalmente. </summary>
        public DateTime? BlockedUntil { get; set; }

        /// <summary> 
        /// Determina si la carpeta se encuentra actualmente bajo un bloqueo temporal de seguridad. 
        /// </summary>
        public bool IsCurrentlyBlocked =>
            IsBlocked && BlockedUntil.HasValue && BlockedUntil.Value > DateTime.UtcNow;
    }
}
