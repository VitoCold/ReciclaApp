# Publicación GIRA E2E para Android

## Ambientes

- Debug por defecto: DEV, emulador Android http://10.0.2.2:5298/ (otros destinos localhost).
- Release por defecto: E2E, https://cersys.contugas.com.pe:8444/GiraApi/
- PRD: requiere indicar explícitamente GiraApiBaseUrl. La URL de producción debe ser HTTPS.
- Se puede seleccionar el ambiente con -p:GiraEnvironment=DEV|E2E|PRD y sobrescribir GiraApiBaseUrl.

DEV y E2E tienen identificadores de aplicación independientes. Las sesiones locales también se guardan por ambiente. Al instalar la nueva aplicación DEV, la instalación anterior no se reemplaza; será necesario iniciar sesión.

## Compilar y firmar el APK E2E

En el equipo de desarrollo con .NET 9, MAUI Android y JDK configurados, desde la raíz del repositorio.

Crear el almacén de claves una sola vez, fuera del repositorio. Si ya existe, reutilizarlo. Mantener un respaldo seguro del archivo y de su contraseña para poder instalar actualizaciones sobre el mismo paquete.

```powershell
$keyDir = Join-Path $env:USERPROFILE "GIRA-Keys"
New-Item -ItemType Directory -Force -Path $keyDir | Out-Null
$keystore = Join-Path $keyDir "gira-e2e.keystore"
if (-not (Test-Path $keystore)) {
    keytool -genkeypair -v -keystore $keystore -alias gira-e2e -keyalg RSA -keysize 2048 -validity 10000
    if ($LASTEXITCODE -ne 0) { throw "No se pudo crear el keystore." }
}

```

Publicar con las credenciales del keystore en una variable temporal (mismo password para el almacén y la clave):

```powershell
$secure = Read-Host "Contraseña del keystore E2E" -AsSecureString
$env:GIRA_E2E_SIGNING_PASSWORD = [System.Net.NetworkCredential]::new("", $secure).Password
try {
    dotnet publish .\ReciclaApp\ReciclaApp.csproj `
        -f net9.0-android -c Release `
        -p:GiraEnvironment=E2E -p:AndroidPackageFormats=apk `
        -p:AndroidKeyStore=true `
        "-p:AndroidSigningKeyStore=$keystore" `
        -p:AndroidSigningKeyAlias=gira-e2e `
        -p:AndroidSigningKeyPass=env:GIRA_E2E_SIGNING_PASSWORD `
        -p:AndroidSigningStorePass=env:GIRA_E2E_SIGNING_PASSWORD
    if ($LASTEXITCODE -ne 0) { throw "Error de publicación." }
} finally {
    Remove-Item Env:GIRA_E2E_SIGNING_PASSWORD -ErrorAction SilentlyContinue
}
```

Buscar el APK terminado en ReciclaApp\bin\Release\net9.0-android\publish (archivo con sufijo -Signed.apk). Distribuir solo el APK firmado, no el keystore. Incrementar ApplicationVersion para nuevas distribuciones.

## Prueba de humo

- Instalar en un teléfono Android, comprobar que el nombre sea GIRA E2E y el login indique Ambiente de pruebas (E2E).
- Iniciar sesión desde una red autorizada, verificar menú y roles, cerrar sesión y reabrir.
- Crear un control, registrar residuo con GPS y foto, consultar la foto desde detalle y edición; verificar archivo en D:\GIRA\uploads del servidor.
- Probar retiro y evidencia de disposición final, monitoreo y exportación Excel.
- La API debe usar certificado HTTPS válido; no deshabilitar su validación.
- Cambiar claves predeterminadas antes de distribuir. Usar datos ficticios y red interna/VPN: los archivos estáticos de evidencias aún no tienen autorización individual.
- Android conserva la configuración de tráfico HTTP para desarrollo; las URL E2E y PRD se validan como HTTPS. La deshabilitación global de tráfico claro por ambiente queda pendiente.
