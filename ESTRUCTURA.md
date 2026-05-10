# FolderGuard - Estructura de Solución

## Arquitectura 3 Capas

```
FolderGuard.sln
├── FolderGuard.Entities/          ← Capa de Entidades (Modelos, DTOs)
│   ├── FolderGuard.Entities.csproj
│   ├── ProtectedFolder.cs
│   ├── UserConfig.cs
│   ├── RecoveryCode.cs
│   └── AccessAttempt.cs
│
├── FolderGuard.Business/          ← Capa de Lógica de Negocio
│   ├── FolderGuard.Business.csproj
│   ├── Interfaces/
│   │   ├── IFolderProtectionService.cs
│   │   ├── IAuthenticationService.cs
│   │   └── IEmailService.cs
│   ├── Services/
│   │   ├── FolderProtectionService.cs
│   │   ├── AuthenticationService.cs
│   │   └── EmailService.cs
│   └── Helpers/
│       ├── CryptoHelper.cs
│       └── ConfigRepository.cs
│
└── FolderGuard.UI/                ← Capa de Presentación (WinForms)
    ├── FolderGuard.UI.csproj
    ├── Program.cs
    └── Forms/
        ├── MainForm.cs
        ├── LoginForm.cs
        ├── SetupForm.cs
        ├── FolderManagerForm.cs
        └── RecoveryForm.cs
```

## Patrones de Diseño Aplicados
- **Repository Pattern**: ConfigRepository para persistencia JSON
- **Service Layer Pattern**: Servicios encapsulan lógica de negocio
- **Strategy Pattern**: IEmailService permite múltiples proveedores
- **Factory Method**: Creación de instancias de servicio
- **Observer**: Eventos en formularios para notificaciones

## Principios SOLID
- **S** - Cada clase tiene una única responsabilidad
- **O** - Servicios extensibles sin modificar código existente
- **L** - Interfaces correctamente sustituibles
- **I** - Interfaces segregadas por funcionalidad
- **D** - Inyección de dependencias en constructores
