# 🔒 FolderGuard

**FolderGuard** es una aplicación de escritorio avanzada para Windows diseñada para proteger carpetas mediante el control de permisos nativos de NTFS. A diferencia de otras aplicaciones que simplemente ocultan archivos, FolderGuard aplica restricciones de seguridad a nivel de sistema operativo, garantizando que tus datos permanezcan inaccesibles incluso si la aplicación no está en ejecución.

---

## ✨ Características Principales

- **Protección a Nivel NTFS:** Bloquea carpetas usando reglas de denegación de acceso nativas de Windows. Al intentar abrir una carpeta protegida, el sistema mostrará el mensaje de "Acceso Denegado".
- **Autenticación por PIN:** Acceso protegido a la aplicación mediante un PIN de seguridad cifrado.
- **Recuperación de Cuenta:** Sistema de recuperación de PIN mediante envío de códigos OTP por correo electrónico (Configuración SMTP personalizada).
- **Interfaz Moderna (Dark Theme):** UI elegante y funcional con soporte para redimensionamiento fluido y alta resolución (DPI Awareness).
- **Heurísticas de UX:** Diseño basado en las 10 Heurísticas de Nielsen para garantizar una experiencia de usuario fluida y profesional.
- **Arquitectura Robusta:** Construido siguiendo los principios SOLID y patrones de diseño (Repository, Service Layer, Observer).

---

## 🛠️ Tecnologías Utilizadas

- **Lenguaje:** C# (.NET Framework 4.8 / .NET Core compatible)
- **Interfaz:** Windows Forms (WinForms) con Custom Dark Theme
- **Persistencia:** JSON con cifrado para configuraciones sensibles
- **Seguridad:** ACL (Access Control Lists) de Windows, SHA-256 para hashing de PIN

---

## 🏗️ Arquitectura del Software

La solución sigue una arquitectura de **3 Capas** para asegurar la mantenibilidad y escalabilidad:

1.  **Capa de Entidades (`FolderGuard.Entities`):** Modelos de datos puros.
2.  **Capa de Negocio (`FolderGuard.Business`):** Lógica de protección, validaciones y servicios de correo.
3.  **Capa de Presentación (`FolderGuard.UI`):** Interfaz de usuario y manejo de interacción.

Para más detalles, consulta el archivo [ESTRUCTURA.md](./ESTRUCTURA.md).

---

## 🚀 Instalación y Configuración

### Requisitos
- Windows 10 o Windows 11.
- .NET Framework 4.8 o superior.

### Pasos para Desarrolladores
1.  Clona el repositorio:
    ```bash
    git clone https://github.com/tu-usuario/FolderGuard.git
    ```
2.  Abre la solución `FolderGuard.sln` en Visual Studio.
3.  Restaura los paquetes NuGet (si los hay).
4.  Compila y ejecuta el proyecto `FolderGuard.UI`.

---

## 📖 Modo de Uso

1.  **Configuración Inicial:** Al abrir la app por primera vez, deberás configurar tu PIN de acceso y los datos de tu servidor SMTP (ej. Gmail App Password) para la recuperación de cuenta.
2.  **Agregar Carpetas:** Arrastra o selecciona las carpetas que deseas proteger. Automáticamente quedarán bloqueadas para el explorador de Windows.
3.  **Desbloqueo:** Para acceder a tus archivos, entra en FolderGuard, selecciona la carpeta y pulsa "Desbloquear" ingresando tu PIN.
4.  **Gestión Centralizada:** Usa el botón "Bloquear todo" para asegurar todas tus carpetas instantáneamente antes de alejarte del equipo.

---

## 🛡️ Seguridad y Privacidad

FolderGuard no sube tus archivos a la nube. Todas las operaciones de cifrado y cambio de permisos ocurren localmente en tu máquina. Los datos de configuración se guardan en la carpeta local de la aplicación con niveles de cifrado para el PIN.

---

## 📜 Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo `LICENSE` para más detalles.

---

**Desarrollado con ❤️ por Stin Joss**
