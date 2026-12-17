# GIRA offline: fase 1

Infraestructura SQLite sin conexión a pantallas ni API. Base separada por ambiente, URL y GUID de usuario autenticado. Los registros y operaciones se guardan atómicamente; maestros tienen fecha de descarga. Los GUID de operación evitan duplicados locales, no garantizan idempotencia en el servidor.

## Validación
- dotnet run --project tests/GiraOfflineSmoke/GiraOfflineSmoke.csproj
- dotnet build ReciclaApp/ReciclaApp.csproj -f net9.0-android -c Release -p:GiraEnvironment=E2E

## Pendientes antes de habilitar datos reales
- Política de cifrado y exclusión de backups, control de acceso y cierre de sesión.
- Descarga de maestros, sesión offline con vigencia, persistencia de fotografías.
- Integración de formularios y motor de sincronización con dependencias y reintentos.
- Validar idempotencia de API y manejo de respuestas ambiguas.
- Pruebas en dispositivo, incluyendo cierre forzado y reinicio.

SQLite no está cifrado por esta fase; no guardar tokens ni contraseñas en él. No se habilita todavía el uso offline en producción.
