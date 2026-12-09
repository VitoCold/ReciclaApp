# GIRA · Versionamiento automático Android

Desde este sprint, el proyecto calcula la versión visible y el código Android durante MSBuild, tanto para Debug como Release, sin paquetes adicionales. No se cambia el ambiente ni la API.

- GiraMajorVersion = 1 y GiraMinorVersion = 0: se editan únicamente al decidir una nueva serie.
- Revisión = `git rev-list --first-parent --count HEAD`.
- ApplicationDisplayVersion = mayor.menor.revisión; ApplicationVersion = revisión.
- Ejemplo ilustrativo: revisión 125 produce 1.0.125 y código Android 125.
- El login muestra el valor instalado a través de AppInfo.Current.VersionString.

## Archivar desde Visual Studio

Actualizar master, limpiar y recompilar Release/Android, y usar Archivar normalmente. El resultado del cálculo aparece en la salida de compilación. Firmar con el keystore habitual.

```powershell
git switch master
git pull --ff-only origin master
git rev-list --first-parent --count HEAD
```

No se incrementa el número por cada compilación; el mismo commit da la misma revisión. Los cambios no confirmados tampoco incrementan el número. Distribuir únicamente commits de master con historial completo y sin reescritura; ramas paralelas, rebases o force-push no garantizan números crecientes. Si se distribuyó antes un código Android mayor al contador, hay que resolver ese salto antes de instalar actualizaciones. El clon superficial se rechaza para evitar códigos incorrectos. Git debe estar disponible en PATH de Visual Studio.

## Comprobación pendiente

Compilar y archivar en Android con .NET 9; verificar en la salida de MSBuild el mensaje GIRA, el versionName y versionCode del APK final y la versión en el login. Repetir con el mismo commit y con un nuevo commit de master. Comprobar instalación sobre la versión previa con la misma firma. No se ejecutó la compilación MAUI en el entorno del asistente.

El cálculo se limita a Android; otras plataformas conservan los valores base hasta que se defina su distribución.
