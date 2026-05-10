using System.Collections.Generic;
using FolderGuard.Entities;

namespace FolderGuard.Business.Interfaces
{
    // ─────────────────────────────────────────────────────────
    // ISP: Interfaces segregadas por responsabilidad (SOLID-I)
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Contrato para la gestión de carpetas protegidas.
    /// </summary>
    public interface IFolderProtectionService
    {
        IEnumerable<ProtectedFolder> GetAllFolders();
        ProtectedFolder GetFolder(string id);
        void AddFolder(string folderPath, string displayName);
        void RemoveFolder(string id);
        bool UnlockFolder(string id, string pin);
        void LockFolder(string id);
        void LockAllFolders();
    }

    /// <summary>
    /// Contrato para autenticación y gestión del PIN.
    /// </summary>
    public interface IAuthenticationService
    {
        bool IsConfigured();
        void SetupPin(string pin, string recoveryEmail);
        bool ValidatePin(string pin);
        void ChangePin(string currentPin, string newPin);
        bool ValidateRecoveryCode(string code);
        void ResetPinWithCode(string code, string newPin);
        UserConfig GetUserConfig();
    }

    /// <summary>
    /// Contrato para el envío de correos (Strategy Pattern).
    /// Permite intercambiar el proveedor de email sin romper la lógica.
    /// </summary>
    public interface IEmailService
    {
        void SendRecoveryCode(string toEmail, string code);
    }

    /// <summary>
    /// Contrato para el servicio de recuperación de acceso.
    /// </summary>
    public interface IRecoveryService
    {
        /// <summary>
        /// Genera un código, lo persiste y envía el email.
        /// </summary>
        void InitiateRecovery(string email);

        /// <summary>
        /// Valida el código ingresado por el usuario.
        /// </summary>
        bool ValidateCode(string code);

        /// <summary>
        /// Aplica el nuevo PIN si el código es válido.
        /// </summary>
        bool ResetPin(string code, string newPin);
    }
}
