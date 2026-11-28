# GIRA MAUI: ambientes y publicación Android

El ambiente se selecciona con la propiedad MSBuild `GiraEnvironment`. Debug usa DEV por defecto; Release usa E2E. PRD se bloquea hasta definir su URL. Los identificadores Android son independientes: `com.contugas.gira.dev`, `com.contugas.gira.e2e` y `com.contugas.gira`.

DEV: emulador Android `http://10.0.2.2:5298/`; otros destinos locales `http://localhost:5298/`. E2E: `https://cersys.contugas.com.pe:8444/GiraApi/`. No se desactiva la validación TLS.

## Comprobaciones y compilación

Desde la raíz del repositorio, con .NET 9 y la carga MAUI Android instalados:

```powershell
dotnet run --project tests/GiraUrlSmoke/GiraUrlSmoke.csproj
dotnet build ReciclaApp/ReciclaApp.csproj -f net9.0-android -c Debug -p:GiraEnvironment=DEV
dotnet build ReciclaApp/ReciclaApp.csproj -f net9.0-android -c Release -p:GiraEnvironment=E2E
```

Usar rutas de endpoint relativas (por ejemplo, `api/auth/login`, sin barra inicial). Las evidencias almacenadas como `/uploads/...` se resuelven con el prefijo de la aplicación. No se cambian los registros ni la ruta física del servidor.

## APK firmado

Crear y custodiar un keystore exclusivo de E2E fuera del repositorio. Si ya existe, reutilizarlo.

```powershell
keytool -genkeypair -v -keystore C:\GIRA\keys\gira-e2e.keystore -alias gira-e2e -keyalg RSA -keysize 2048 -validity 10000
```

Configurar las variables locales `GIRA_E2E_KEY_PASS` y `GIRA_E2E_STORE_PASS` con los secretos correspondientes, sin guardar contraseñas en Git ni en scripts.

```powershell
dotnet publish ReciclaApp/ReciclaApp.csproj -f net9.0-android -c Release -p:GiraEnvironment=E2E -p:AndroidPackageFormats=apk -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=C:\GIRA\keys\gira-e2e.keystore -p:AndroidSigningKeyAlias=gira-e2e -p:AndroidSigningKeyPass=env:GIRA_E2E_KEY_PASS -p:AndroidSigningStorePass=env:GIRA_E2E_STORE_PASS
```

La salida esperada se encuentra en `ReciclaApp/bin/Release/net9.0-android/publish/`. Verificar la firma con apksigner y probar en un dispositivo físico antes de distribuir. Incrementar ApplicationVersion para las siguientes versiones.

## Puerta de distribución

- Rotar la clave del administrador y las cuentas de prueba mediante Administración > Usuarios > Restablecer clave. No compartir secretos en Git.
- Confirmar que las claves anteriores no funcionan y revisar sesiones existentes.
- Instalar el APK firmado y confirmar GIRA E2E en login y controles.
- Probar login, catálogo, registro, cámara, ubicación, subida y reapertura de evidencias (rol autorizado), cierre de sesión y reinicio.
- Confirmar que las evidencias se conservan en el servidor E2E y que PRD no compila hasta habilitarse.
