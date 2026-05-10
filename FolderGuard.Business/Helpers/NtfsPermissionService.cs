using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FolderGuard.Business.Helpers
{
    /// <summary>
    /// Aplica y revoca permisos NTFS sobre carpetas para bloquear acceso real desde el SO.
    /// Responsabilidad única: solo maneja ACLs de Windows (SOLID-S).
    ///
    /// Estrategia:
    ///   - Bloquear  → agrega regla DENY de lectura/listado al usuario actual
    ///   - Desbloquear → elimina esa regla DENY
    ///
    /// NOTA: Requiere que la app corra con permisos de propietario de la carpeta.
    /// Si la carpeta pertenece al usuario actual, funciona sin ser Administrador.
    /// </summary>
    public class NtfsPermissionService
    {
        private static readonly SecurityIdentifier CurrentUser =
            WindowsIdentity.GetCurrent().User;

        public static void LockFolder(string path)
        {
            if (!Directory.Exists(path)) return;

            try
            {
                var di = new DirectoryInfo(path);
                var acl = di.GetAccessControl();

                // 1. Definimos los derechos que bloquean el acceso pero permiten la interacción del Shell.
                // Denegamos Listar y Escritura, pero NO Traverse (Ejecución), para que Explorer
                // pueda intentar entrar y disparar el mensaje de "Acceso Denegado" de Windows.
                var rights = FileSystemRights.ListDirectory | 
                             FileSystemRights.ReadData | 
                             FileSystemRights.WriteData |
                             FileSystemRights.CreateFiles |
                             FileSystemRights.CreateDirectories |
                             FileSystemRights.AppendData |
                             FileSystemRights.Delete |
                             FileSystemRights.DeleteSubdirectoriesAndFiles |
                             FileSystemRights.WriteAttributes |
                             FileSystemRights.WriteExtendedAttributes |
                             FileSystemRights.Synchronize;
                var denyRule = new FileSystemAccessRule(
                    CurrentUser,
                    rights,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None,
                    AccessControlType.Deny);

                // 2. Usamos SetAccessRule en lugar de Add para limpiar cualquier regla previa 
                // de este usuario y aplicar la nueva de forma limpia.
                acl.SetAccessRule(denyRule);
                di.SetAccessControl(acl);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al bloquear: {ex.Message}");
            }
        }

        public static void UnlockFolder(string path)
        {
            if (!Directory.Exists(path)) return;

            try
            {
                var di = new DirectoryInfo(path);
                var acl = di.GetAccessControl();

                // Eliminamos cualquier regla DENY para el usuario actual
                var rules = acl.GetAccessRules(true, false, typeof(SecurityIdentifier));
                bool changed = false;

                foreach (FileSystemAccessRule rule in rules)
                {
                    if (rule.AccessControlType == AccessControlType.Deny && 
                        rule.IdentityReference.Equals(CurrentUser))
                    {
                        acl.RemoveAccessRule(rule);
                        changed = true;
                    }
                }

                if (changed)
                {
                    di.SetAccessControl(acl);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al desbloquear: {ex.Message}");
            }
        }

        /// <summary>
        /// Comprueba si la carpeta tiene actualmente una regla DENY del usuario actual.
        /// </summary>
        public static bool IsFolderNtfsLocked(string path)
        {
            if (!Directory.Exists(path)) return false;

            try
            {
                var di = new DirectoryInfo(path);
                var acl = di.GetAccessControl();
                var rules = acl.GetAccessRules(true, false, typeof(SecurityIdentifier));

                foreach (FileSystemAccessRule rule in rules)
                {
                    if (rule.AccessControlType == AccessControlType.Deny &&
                        rule.IdentityReference.Equals(CurrentUser) &&
                        (rule.FileSystemRights & FileSystemRights.ListDirectory) != 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Limpia todas las reglas DENY del usuario actual en la carpeta.
        /// Se llama al quitar una carpeta del registro para restaurar acceso.
        /// </summary>
        public static void RestoreAllPermissions(string path)
        {
            if (!Directory.Exists(path)) return;

            try
            {
                var di = new DirectoryInfo(path);
                var acl = di.GetAccessControl();
                var rules = acl.GetAccessRules(true, false, typeof(SecurityIdentifier));

                foreach (FileSystemAccessRule rule in rules)
                {
                    if (rule.AccessControlType == AccessControlType.Deny &&
                        rule.IdentityReference.Equals(CurrentUser))
                    {
                        acl.RemoveAccessRule(rule);
                    }
                }
                di.SetAccessControl(acl);
            }
            catch { /* Silencioso en limpieza */ }
        }
    }
}

