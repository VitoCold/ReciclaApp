# GIRA · Ayuda contextual
- InfoHint es un componente MAUI reutilizable con icono SVG, área táctil de 48 DIP y diálogo nativo con el texto explicativo original. Permite mostrar icono solo o icono con etiqueta breve.
- Resumen del registro: «Solo lectura» junto al título, visible cuando la condición existente de edición es falsa. La explicación distingue estado del registro, control no activo y autoría. No altera los permisos.
- Ayudas generales de listados junto al título, ayudas de formularios y explicaciones de bloqueo en administración se consultan bajo demanda.
- Se conservan errores, requisitos obligatorios de evidencias, observaciones ambientales, mensajes de lista vacía y confirmaciones de acciones críticas visibles donde correspondan.
- Se corrige un atributo visual inválido que había quedado en Picker.Items de asignación, sin cambiar sus opciones.
- No se modifican API, SQL, contratos ni reglas de negocio.
## Validación pendiente
Compilar Android; verificar la visibilidad de Solo lectura con autor y no autor, registros en proceso y finalizados, apertura y cierre de los diálogos, legibilidad y pulsación en pantallas estrechas. Comprobar que los campos bloqueados y los mensajes de validación mantienen su comportamiento.
