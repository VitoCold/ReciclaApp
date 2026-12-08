# GIRA · Tarjetas compactas
Se extiende el patrón aprobado en Controles de generación a los listados operativos, sus detalles, monitoreo, trazabilidad, reportes y maestros administrativos.

- Títulos y cantidades relevantes al inicio, datos secundarios agrupados, espaciado reducido y texto con ajuste de línea.
- Iconos SVG existentes y acciones principales y secundarias diferenciadas; se conservan los botones condicionados por permisos.
- Los listados administrativos muestran nombre, estado, datos de contexto y acciones. Los estados Activo/Inactivo se distinguen visualmente.
- Se mantienen todas las rutas, eventos, identificadores, propiedades enlazadas, unidades, cantidades, evidencias y validaciones. No hay cambios en C#, API, contratos ni SQL en este commit.
- Las tarjetas que contienen fotografías o controles de edición conservan los elementos necesarios; no se fuerza una altura fija ni se pretende una reducción uniforme de altura.

## Validación
Compilar la versión Android E2E. Revisar pantallas estrechas, fuente ampliada, datos largos y estados variados. Verificar trazabilidad, traslado, retiro, edición y activación/desactivación, permisos, fotografías, conciliación y reportes. No se ha compilado ni ejecutado desde este entorno.
