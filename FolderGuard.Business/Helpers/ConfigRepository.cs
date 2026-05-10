using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using FolderGuard.Business.Services;
using FolderGuard.Entities;

namespace FolderGuard.Business.Helpers
{
    /// <summary>
    /// Repositorio de configuración: persiste datos en JSON local CIFRADO con DPAPI.
    /// Repository Pattern + Single Responsibility (SOLID-S).
    /// </summary>
    public class ConfigRepository
    {
        private readonly string _configDir;
        private readonly string _userConfigPath;
        private readonly string _foldersPath;
        private readonly string _recoveryPath;
        private readonly string _smtpPath;

        // Entropía opcional para DPAPI (añade una capa extra de seguridad)
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("FolderGuard_Shield_2026");

        public ConfigRepository()
        {
            _configDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "FolderGuard");
            Directory.CreateDirectory(_configDir);

            _userConfigPath = Path.Combine(_configDir, "config.dat");
            _foldersPath    = Path.Combine(_configDir, "folders.dat");
            _recoveryPath   = Path.Combine(_configDir, "recovery.dat");
            _smtpPath       = Path.Combine(_configDir, "smtp.dat");
        }

        // ── UserConfig ──────────────────────────────────────────────

        public UserConfig LoadUserConfig()
        {
            return LoadAndDecrypt<UserConfig>(_userConfigPath) ?? new UserConfig();
        }

        public void SaveUserConfig(UserConfig config)
        {
            config.LastModifiedAt = DateTime.UtcNow;
            EncryptAndSave(_userConfigPath, config);
        }

        // ── ProtectedFolders ────────────────────────────────────────

        public List<ProtectedFolder> LoadFolders()
        {
            return LoadAndDecrypt<List<ProtectedFolder>>(_foldersPath) ?? new List<ProtectedFolder>();
        }

        public void SaveFolders(List<ProtectedFolder> folders)
        {
            EncryptAndSave(_foldersPath, folders);
        }

        // ── RecoveryCode ────────────────────────────────────────────

        public RecoveryCode LoadRecoveryCode()
        {
            return LoadAndDecrypt<RecoveryCode>(_recoveryPath) ?? new RecoveryCode();
        }

        public void SaveRecoveryCode(RecoveryCode code)
        {
            EncryptAndSave(_recoveryPath, code);
        }

        public void ClearRecoveryCode()
        {
            if (File.Exists(_recoveryPath))
                File.Delete(_recoveryPath);
        }

        // ── SmtpSettings ────────────────────────────────────────────

        public SmtpSettings LoadSmtpSettings()
        {
            return LoadAndDecrypt<SmtpSettings>(_smtpPath) ?? new SmtpSettings();
        }

        public void SaveSmtpSettings(SmtpSettings settings)
        {
            EncryptAndSave(_smtpPath, settings);
        }

        // ── Helpers de Cifrado y Serialización ──────────────────────

        private void EncryptAndSave<T>(string path, T obj)
        {
            try
            {
                // 1. Serializar a JSON
                string json = SerializeJson(obj);
                byte[] data = Encoding.UTF8.GetBytes(json);

                // 2. Cifrar con DPAPI (Data Protection API)
                // Esto vincula los datos al usuario de Windows actual y a la máquina.
                byte[] encryptedData = ProtectedData.Protect(data, Entropy, DataProtectionScope.CurrentUser);

                // 3. Guardar
                File.WriteAllBytes(path, encryptedData);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al guardar datos protegidos: {ex.Message}");
            }
        }

        private T? LoadAndDecrypt<T>(string path) where T : class
        {
            if (!File.Exists(path)) return null;

            try
            {
                // 1. Leer datos cifrados
                byte[] encryptedData = File.ReadAllBytes(path);

                // 2. Descifrar
                byte[] data = ProtectedData.Unprotect(encryptedData, Entropy, DataProtectionScope.CurrentUser);

                // 3. Deserializar
                string json = Encoding.UTF8.GetString(data);
                return DeserializeJson<T>(json);
            }
            catch
            {
                // Si falla el descifrado (ej. cambio de usuario o archivo corrupto), 
                // devolvemos null para forzar re-configuración o manejo de error.
                return null;
            }
        }

        private static string SerializeJson<T>(T obj)
        {
            using var ms = new MemoryStream();
            var ser = new DataContractJsonSerializer(typeof(T));
            ser.WriteObject(ms, obj);
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        private static T DeserializeJson<T>(string json)
        {
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var ser = new DataContractJsonSerializer(typeof(T));
            return (T)ser.ReadObject(ms);
        }

        public string GetConfigDirectory() => _configDir;
    }
}
