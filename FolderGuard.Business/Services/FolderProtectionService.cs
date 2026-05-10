using System;
using System.Collections.Generic;
using System.Linq;
using FolderGuard.Business.Helpers;
using FolderGuard.Business.Interfaces;
using FolderGuard.Entities;

namespace FolderGuard.Business.Services
{
    /// <summary>
    /// Gestiona el ciclo de vida de carpetas protegidas.
    /// Aplica bloqueos NTFS reales: la carpeta queda inaccesible
    /// desde el Explorador de Windows mientras está bloqueada.
    /// </summary>
    public class FolderProtectionService : IFolderProtectionService
    {
        private readonly ConfigRepository _repo;
        private readonly IAuthenticationService _authService;
        private List<ProtectedFolder> _folders;

        public FolderProtectionService(
            ConfigRepository repo,
            IAuthenticationService authService)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _folders = _repo.LoadFolders();
            SyncNtfsOnStartup();
        }

        public IEnumerable<ProtectedFolder> GetAllFolders() => _folders.AsReadOnly();

        public ProtectedFolder GetFolder(string id) =>
            _folders.FirstOrDefault(f => f.Id == id);

        // ── Agregar / Quitar ─────────────────────────────────────────

        /// <summary>
        /// Agrega la carpeta al registro y aplica inmediatamente el bloqueo NTFS.
        /// </summary>
        public void AddFolder(string folderPath, string displayName)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("La ruta de la carpeta no puede estar vacía.");

            if (!System.IO.Directory.Exists(folderPath))
                throw new System.IO.DirectoryNotFoundException($"La carpeta no existe: {folderPath}");

            if (_folders.Any(f => f.FolderPath.Equals(folderPath, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Esta carpeta ya está protegida.");

            var folder = new ProtectedFolder
            {
                FolderPath = folderPath,
                DisplayName = string.IsNullOrWhiteSpace(displayName)
                    ? System.IO.Path.GetFileName(folderPath)
                    : displayName,
                IsLocked = true,
                CreatedAt = DateTime.UtcNow
            };

            NtfsPermissionService.LockFolder(folderPath);

            _folders.Add(folder);
            Persist();
        }

        /// <summary>
        /// Quita la carpeta del registro y RESTAURA sus permisos NTFS.
        /// </summary>
        public void RemoveFolder(string id)
        {
            var folder = RequireFolder(id);
            NtfsPermissionService.RestoreAllPermissions(folder.FolderPath);
            _folders.Remove(folder);
            Persist();
        }

        // ── Bloqueo / Desbloqueo ─────────────────────────────────────

        /// <summary>
        /// Valida el PIN y, si es correcto, quita la regla DENY de NTFS.
        /// </summary>
        public bool UnlockFolder(string id, string pin)
        {
            var folder = RequireFolder(id);

            if (folder.IsCurrentlyBlocked)
                throw new InvalidOperationException(
                    $"Carpeta bloqueada hasta {folder.BlockedUntil:HH:mm:ss}. Demasiados intentos fallidos.");

            var config = _authService.GetUserConfig();
            bool ok = _authService.ValidatePin(pin);

            if (ok)
            {
                NtfsPermissionService.UnlockFolder(folder.FolderPath);

                folder.IsLocked = false;
                folder.FailedAttempts = 0;
                folder.IsBlocked = false;
                folder.BlockedUntil = null;
                folder.LastAccessedAt = DateTime.UtcNow;
            }
            else
            {
                folder.FailedAttempts++;
                if (folder.FailedAttempts >= config.MaxFailedAttempts)
                {
                    folder.IsBlocked = true;
                    folder.BlockedUntil = DateTime.UtcNow.AddMinutes(config.LockoutMinutes);
                }
            }

            Persist();
            return ok;
        }

        /// <summary>
        /// Aplica la regla DENY de NTFS → carpeta inaccesible en Explorer.
        /// </summary>
        public void LockFolder(string id)
        {
            var folder = RequireFolder(id);
            NtfsPermissionService.LockFolder(folder.FolderPath);
            folder.IsLocked = true;
            Persist();
        }

        /// <summary>Bloquea todas las carpetas: aplica DENY NTFS en cada una.</summary>
        public void LockAllFolders()
        {
            foreach (var f in _folders)
            {
                NtfsPermissionService.LockFolder(f.FolderPath);
                f.IsLocked = true;
            }
            Persist();
        }

        // ── Sincronización al inicio ─────────────────────────────────

        /// <summary>
        /// Al arrancar, sincroniza el estado lógico (IsLocked) con el DENY real de NTFS.
        /// </summary>
        private void SyncNtfsOnStartup()
        {
            bool changed = false;
            foreach (var folder in _folders)
            {
                if (!System.IO.Directory.Exists(folder.FolderPath)) continue;

                bool ntfsLocked = NtfsPermissionService.IsFolderNtfsLocked(folder.FolderPath);

                if (folder.IsLocked && !ntfsLocked)
                {
                    try { NtfsPermissionService.LockFolder(folder.FolderPath); changed = true; }
                    catch { }
                }
                else if (!folder.IsLocked && ntfsLocked)
                {
                    try { NtfsPermissionService.UnlockFolder(folder.FolderPath); changed = true; }
                    catch { }
                }
            }
            if (changed) Persist();
        }

        // ── Helpers ─────────────────────────────────────────────────

        private ProtectedFolder RequireFolder(string id)
        {
            var folder = GetFolder(id);
            if (folder == null)
                throw new KeyNotFoundException($"Carpeta no encontrada: {id}");
            return folder;
        }

        private void Persist() => _repo.SaveFolders(_folders);
    }
}
