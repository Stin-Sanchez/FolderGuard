using System;
using FolderGuard.Business.Helpers;
using FolderGuard.Business.Interfaces;
using FolderGuard.Entities;

namespace FolderGuard.Business.Services
{
    /// <summary>
    /// Coordina el flujo completo de recuperación de contraseña.
    /// Responsabilidad única: orquesta RecoveryCode + Email + Auth (SOLID-S/D).
    /// </summary>
    public class RecoveryService : IRecoveryService
    {
        private readonly IAuthenticationService _authService;
        private readonly IEmailService          _emailService;
        private readonly ConfigRepository       _repo;

        public RecoveryService(
            IAuthenticationService authService,
            IEmailService          emailService,
            ConfigRepository       repo)
        {
            _authService  = authService  ?? throw new ArgumentNullException(nameof(authService));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
            _repo         = repo         ?? throw new ArgumentNullException(nameof(repo));
        }

        /// <summary>
        /// Genera un código de 6 dígitos, lo persiste y envía el email al correo registrado.
        /// Lanza excepción si el email no coincide con el registrado.
        /// </summary>
        public void InitiateRecovery(string email)
        {
            var config = _authService.GetUserConfig();

            if (!config.IsConfigured)
                throw new InvalidOperationException("FolderGuard no está configurado.");

            if (!string.Equals(config.RecoveryEmail, email?.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException(
                    "El email no coincide con el registrado para recuperación.");

            // Invalidar código anterior si existía
            _repo.ClearRecoveryCode();

            var recoveryCode = RecoveryCode.Create(email ?? string.Empty, lifetimeMinutes: 15);
            _repo.SaveRecoveryCode(recoveryCode);

            _emailService.SendRecoveryCode(email ?? string.Empty, recoveryCode.Code ?? string.Empty);
        }

        /// <summary>Valida que el código exista, no esté vencido y no haya sido usado.</summary>
        public bool ValidateCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;
            var stored = _repo.LoadRecoveryCode();
            return stored != null && stored.Code == code.Trim() && stored.IsValid();
        }

        /// <summary>
        /// Resetea el PIN si el código es válido, luego invalida el código.
        /// </summary>
        public bool ResetPin(string code, string newPin)
        {
            if (!ValidateCode(code)) return false;

            try
            {
                _authService.ResetPinWithCode(code, newPin);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
