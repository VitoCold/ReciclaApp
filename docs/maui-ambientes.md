# GIRA · Ambientes MAUI

| Ambiente | URL | Selección |
|---|---|---|
| DEV | http://10.0.2.2:5298/ (Android), http://localhost:5298/ (otros) | Debug por defecto |
| E2E | https://cersys.contugas.com.pe:8444/GiraApi/ | Release por defecto; GiraEnvironment=E2E |
| PRD | URL HTTPS real por confirmar | Selección explícita GiraEnvironment=PRD; GIRA_PRD_API_URL o GiraApiBaseUrl obligatorio |

No se modifica ni vuelve a publicar la API. No se incluye un token, contraseña ni clave de firma en Git. Se conserva ApplicationId para actualizar el APK con la misma firma y se separan las sesiones por ambiente y URL: el usuario deberá autenticarse de nuevo.

## Archivado E2E en Visual Studio
Seleccionar Release y Android, compilar y usar Archivar. E2E es el ambiente por defecto de Release durante este sprint; no requiere configurar la URL PRD. El login muestra la versión instalada de la aplicación mediante AppInfo.Current.VersionString, sin identificar visualmente el ambiente. PRD se selecciona exclusivamente de forma explícita.

## Compatibilidad Android y distribución
El mínimo de instalación es Android 14 (API 34). Se conserva net9.0-android como framework objetivo; no se limita la versión máxima del sistema operativo. Los dispositivos con Android 13 o anterior no podrán instalar esta versión. AndroidPackageFormats=apk genera un APK para distribución directa, en lugar de AAB. Firmar con el mismo keystore para actualizar instalaciones existentes. Antes de distribuir, comprobar instalación, login, permisos de cámara y GPS, evidencias y flujo E2E en Android 14 y versiones posteriores. La configuración no equivale a una prueba de compatibilidad ejecutada.

## Compilación (PowerShell, desde la raíz)

```powershell
dotnet build .\ReciclaApp\ReciclaApp.csproj -f net9.0-android -c Debug -p:GiraEnvironment=E2E
$env:GIRA_PRD_API_URL = "https://HOST-PRD/RUTA/"
dotnet build .\ReciclaApp\ReciclaApp.csproj -f net9.0-android -c Release -p:GiraEnvironment=PRD
```

Sustituye el ejemplo por la dirección PRD confirmada. El valor debe ser la base de la aplicación, no /api/auth/login. La barra final se normaliza. Para Visual Studio, inicia desde una terminal que ya tenga la variable definida o pasa la propiedad MSBuild. Para distribuir, firma el APK con el keystore existente y verifica que ApplicationVersion sea superior al de la versión instalada. El contador se calcula automáticamente para Android; consulta [versionamiento](maui-versionamiento.md). No se almacenan las claves de firma.

## Antes de distribuir
Verificar que la URL y el certificado son válidos, login con cuenta PRD autorizada, permisos, fotos de registros (incluidas las rutas /uploads/ con prefijo IIS), GPS, cierre de sesión y flujo integral. La configuración no verifica conectividad por sí sola. No se ha ejecutado compilación Android desde este entorno.

Si la URL utilizada en E2E se reutiliza después como PRD, solo se debe indicar explícitamente tras confirmar el cambio de ambiente en el servidor. Release selecciona E2E por defecto. Una compilación PRD nunca hereda automáticamente la dirección E2E.
