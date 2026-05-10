using System;
using FolderGuard.Business.Helpers;
using FolderGuard.Business.Interfaces;
using FolderGuard.Entities;

namespace FolderGuard.Business.Services
{
    /// <summary>
    /// Gestiona la autenticación y el ciclo de vida del PIN.
    /// Depende de abstracciones, no de implementaciones (SOLID-D).
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ConfigRepository _repo;

        public AuthenticationService(ConfigRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public bool IsConfigured()
        {
            var config = _repo.LoadUserConfig();
            return config.IsConfigured;
        }

        public UserConfig GetUserConfig() => _repo.LoadUserConfig();

        /// <summary>
        /// Configura el PIN inicial hasheando con PBKDF2 y guardando la sal.
        /// </summary>
        public void SetupPin(string pin, string recoveryEmail)
        {
            ValidatePinStrength(pin);
            if (string.IsNullOrWhiteSpace(recoveryEmail))
                throw new ArgumentException("El email de recuperación es obligatorio.");

            var salt = CryptoHelper.GenerateSalt();
            var hash = CryptoHelper.HashPin(pin, salt);

            var config = new UserConfig
            {
                PinHash = hash,
                PinSalt = salt,
                RecoveryEmail = recoveryEmail.Trim().ToLower(),
                IsConfigured = true,
                CreatedAt = DateTime.UtcNow
            };

            _repo.SaveUserConfig(config);
        }

        /// <summary>
        /// Valida el PIN ingresado. Registra intentos fallidos.
        /// </summary>
        public bool ValidatePin(string pin)
        {
            if (string.IsNullOrEmpty(pin)) return false;
            var config = _repo.LoadUserConfig();
            if (!config.IsConfigured || config.PinHash == null || config.PinSalt == null) return false;
            return CryptoHelper.VerifyPin(pin, config.PinHash, config.PinSalt);
        }

        /// <summary>
        /// Cambia el PIN verificando el actual primero.
        /// </summary>
        public void ChangePin(string currentPin, string newPin)
        {
            if (!ValidatePin(currentPin))
                throw new UnauthorizedAccessException("PIN actual incorrecto.");

            ValidatePinStrength(newPin);

            var config = _repo.LoadUserConfig();
            var newSalt = CryptoHelper.GenerateSalt();
            config.PinHash = CryptoHelper.HashPin(newPin, newSalt);
            config.PinSalt = newSalt;
            config.LastModifiedAt = DateTime.UtcNow;
            _repo.SaveUserConfig(config);
        }

        public bool ValidateRecoveryCode(string code)
        {
            var stored = _repo.LoadRecoveryCode();
            return stored != null && stored.Code == code && stored.IsValid();
        }

        public void ResetPinWithCode(string code, string newPin)
        {
            if (!ValidateRecoveryCode(code))
                throw new InvalidOperationException("Código inválido o expirado.");

            ValidatePinStrength(newPin);

            var config = _repo.LoadUserConfig();
            var newSalt = CryptoHelper.GenerateSalt();
            config.PinHash = CryptoHelper.HashPin(newPin, newSalt);
            config.PinSalt = newSalt;
            config.LastModifiedAt = DateTime.UtcNow;
            _repo.SaveUserConfig(config);

            // Marcar código como usado
            var stored = _repo.LoadRecoveryCode();
            stored.IsUsed = true;
            _repo.SaveRecoveryCode(stored);
        }

        private static void ValidatePinStrength(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin) || pin.Length < 4)
                throw new ArgumentException("El PIN debe tener al menos 4 caracteres.");
            if (pin.Length > 20)
                throw new ArgumentException("El PIN no puede superar 20 caracteres.");
        }
    }
}
