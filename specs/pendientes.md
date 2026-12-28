# Pendientes

Lo que está sin definir, sin probar o se sabe que no funciona como debería. Al resolver un punto, se quita de acá y se documenta en la spec que corresponda (y en [decisiones](decisiones.md) si hubo una decisión).

## Reglas de negocio sin definir

- **Próximos mantenimientos**: si hace falta avisar por otros medios (email, notificaciones) o guardar el historial de avisos. Hoy solo se consultan.
- **Mantenimiento**: si el reparador debe trabajar en el taller del servicio.
- **Relaciones obligatorias**: desde la 0.20.0 las relaciones simples se pueden asignar en el mismo pedido del alta, así que los validadores ya podrían exigirlas (por ejemplo, el país de una provincia o la marca de un grupo de modelo). Falta decidir cuáles; hoy ninguna se exige ([02 - Dominio](02-dominio/README.md)).
- **Avisos por repuesto o por pieza**: los próximos mantenimientos se controlan por repuesto. Si el usuario registra el cambio con un repuesto específico (un filtro de una marca determinada), el genérico recomendado sigue figurando como vencido. Con los repuestos genéricos de los datos iniciales se va a notar más. Falta decidir si un reemplazo debería contar para todos los repuestos de la misma pieza.
- **Vehículos usados sin historial**: al cargar un auto con años y kilómetros, casi todos los repuestos recomendados figuran como vencidos hasta registrar sus cambios. Es la regla definida en la 0.12.0, pero con las recomendaciones iniciales aparece desde el primer auto.

## Seguridad y operación

- **Ampliar los datos iniciales en bases con datos propios**: los datos iniciales usan Ids fijos. Si ya hay registros cargados por la API en una de esas tablas, una migración que agregue datos puede chocar con sus Ids y la API no arrancaría. Antes de publicar una ampliación, hay que revisar los Ids usados en las bases existentes. Vale también para actualizar a la 0.13.0.
- **Cuentas de rol Usuario sin vínculo** creadas antes de la etapa 2: funcionan, pero no ven datos propios hasta que un administrador las vincule.
- **Ambiente productivo en un servidor**: sin definir hosting ni certificados (la instalación en una PC está resuelta, [08](08-persistencia-y-operacion.md#instalación-en-una-pc)). La carpeta de logs, CORS y los proxies de confianza ya se configuran ([08](08-persistencia-y-operacion.md#configuración)).
- **Paquetes con versión mayor nueva**, postergados con el [criterio de estabilidad](decisiones.md) del 2026-12-19:
  - Swashbuckle.AspNetCore.SwaggerUI 11 y Microsoft.OpenApi 3 (con Microsoft.OpenApi.OData 3.x): cuando se pase a .NET 11.
  - Microsoft.AspNetCore.OData 9.7 o posterior: la 9.7.1 cumple el criterio desde el 2027-02-17. Antes hay que resolver que ignora el `Id` en el cuerpo de un PATCH, que la API debe rechazar con 400. Probado el 2026-12-27: con la 9.7.1 (y `Microsoft.OData.Core` 8.4.4) solo fallan los dos tests de ese caso, porque el `Delta` descarta la clave y `GetChangedPropertyNames` ya no la ve; el contrato no cambia y la suite e2e pasa entera. Una solución que funciona con las dos versiones: rechazarla al leer el cuerpo, en `DeserializadorCuerpos.ApplyStructuralProperty`, cuando el recurso es un `IDelta` y la propiedad es clave del tipo.
