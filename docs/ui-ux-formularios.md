# GIRA · Formularios de operación

- Registro de residuos: campos agrupados, cantidad y unidad destacadas, indicadores de GPS y fotos, contador de evidencias disponibles (no implica que estén guardadas), miniaturas conservadas y acción de cámara secundaria.
- Estilos FormCard y FormInput, encabezados centrados y controles de entrada de al menos 48 DIP.
- Formularios de inicio, asignación, control, retiro, destino final y maestros administrativos adaptados.
- El único cambio de C# añade indicadores visuales basados en TieneUbicacion y TieneFoto; no se modifican permisos, validaciones, captura, persistencia ni llamadas a la API.

## Validación pendiente en Android E2E
Probar registro y edición; GPS concedido/denegado, sin ubicación, fotos existentes y pendientes, eliminación, guardado y errores; comprobar teclado, selectores dependientes, cantidad decimal y textos largos. Verificar asignación, retiros, destino final y maestros. Compilar antes de integrar a master.
