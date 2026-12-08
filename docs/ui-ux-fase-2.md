# GIRA: UI/UX fase 2 (controles de generación)

- Listado: cabecera simétrica, título centrado, tarjetas legibles, estados por código, búsqueda y filtro local de los controles autorizados por la API.
- Detalle: identificación y estado, acciones de ancho completo según las reglas existentes, mayor jerarquía visual, botones secundarios diferenciados.
- Creación/edición: secciones Datos generales y Trabajo y vigencia, mismos campos y validaciones.
- No se alteran API, contratos, SQL, rutas, roles, transiciones ni servicios de autenticación.
- La búsqueda usa código, sede, empresa, proyecto y actividad; combina el texto con el estado seleccionado. El filtro se construye a partir de los estados recibidos. No cambia el alcance de acceso.
- Se conservan el logo, el login y la paleta aprobada.

## Validación en Android E2E
1. Verificar el listado con los roles existentes y que el botón Nuevo control se mantiene restringido.
2. Buscar por código, sede y proyecto; combinar con estado, limpiar búsqueda, cambiar filtro y actualizar deslizando.
3. Probar lista vacía, sin resultados, error de API y cambio de sesión.
4. Verificar colores y textos de todos los estados disponibles y comprobar nombres largos en pantalla estrecha.
5. Crear borrador y editar control observado; comprobar los selectores dependientes, fechas, switch de fecha fin y guardado.
6. En el detalle, ejecutar las acciones autorizadas de revisión, aprobación, observación, inicio, registro y finalización, y verificar equipo y registros.
7. Compilar y ejecutar la regresión E2E antes del merge. No se ha compilado desde el entorno del asistente.
