# GIRA: UI/UX fase 1

## Alcance
- Identidad GIRA, color azul #0753B7, acción primaria verde #087A40, fondo #F4F6F9 y contraste de textos.
- Diccionarios de recursos existentes, claves compatibles, estilos de cabecera y controles táctiles de 48 DIP.
- SVG locales en Resources/Images; referencias PNG conforme al procesamiento de recursos de .NET MAUI. Icono y splash de GIRA. Sin dependencias externas.
- Login: campos accesibles, botón para mostrar/ocultar contraseña, bloqueo mientras se autentica. No cambia el servicio de autenticación.
- Shell: conserva rutas, nombres de elementos y reglas de visibilidad por rol.
- Cabeceras: conserva los manejadores Tapped existentes. Las dos vistas antiguas DetalleResiduoDetallePage y DetalleResiduoFotosPage tenían adornos sin evento; no se les agrega navegación en esta fase.
- La interfaz se mantiene temporalmente en modo claro por las superficies blancas y colores explícitos de las vistas actuales. Modo oscuro completo pendiente.
- Se mantienen claves antiguas de colores por compatibilidad; sus valores se alinean con la paleta GIRA. La eliminación definitiva de alias y la migración de iconos interiores y estados queda para fases siguientes.
- Sin cambios de API, base de datos, contratos, roles, rutas, identificador de paquete ni transiciones de estado.

## Validación antes de integrar
1. Compilar Android con .NET 9 y la configuración E2E utilizada por el equipo.
2. Instalar en el dispositivo de prueba; verificar nombre, icono, splash, login y teclado.
3. Probar contraseña visible/oculta, credenciales incorrectas, inicio válido, sesión restaurada y cierre de sesión.
4. Verificar menú por rol (administrador, ambiental, responsable operativo, registrador según cuentas vigentes), navegación, perfil y retorno.
5. Confirmar que cabeceras y botones son legibles con pantalla estrecha y tamaño de fuente aumentado.
6. Ejecutar el flujo E2E previamente aprobado: control, revisión, ejecución, registro, GPS, fotografía, stock/traslado, retiro y disposición según permisos.
7. Confirmar que reportes y administración siguen operativos y revisar que no se modificó master.
8. Validar contraste y áreas táctiles en dispositivo real. No declarar una prueba superada sin ejecutarla.

## Fuera de alcance
Búsqueda, filtros, dashboard nuevo, rediseño completo de tarjetas y formularios, semántica de estados, modo oscuro y cambios de negocio.
