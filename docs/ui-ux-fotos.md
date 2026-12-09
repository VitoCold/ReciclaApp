# Consulta de fotografías en detalle de registro
- Las miniaturas se muestran para quien ya puede consultar el registro por la API, no únicamente AMBIENTAL.
- Pulsar una miniatura abre un visor modal en modo consulta. No se cambia la autorización de edición, eliminación ni finalización.
- Las rutas /uploads/ se resuelven respecto de la base de la aplicación MAUI para preservar el prefijo de publicación.
- Si hay un conteo de fotos pero ningún enlace resoluble, se muestra un aviso.
- No se modifica la API, sus contratos, SQL ni el servidor publicado.
- Pendiente: compilar Android y probar imágenes existentes con los cuatro roles, publicación E2E con prefijo, visor y retorno; la existencia y accesibilidad real de los archivos en el servidor no se ha comprobado.
