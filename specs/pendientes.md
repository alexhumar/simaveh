# Pendientes

Lo que está sin definir, sin probar o se sabe que no funciona como debería. Al resolver un punto, se quita de acá y se documenta en la spec que corresponda (y en [decisiones](decisiones.md) si hubo una decisión).

## Defectos o comportamientos a revisar

| Tema | Detalle |
| --- | --- |
| **Paginación del servidor vs `$top`** | Las colecciones devuelven a lo sumo 25 elementos por respuesta (`PageSize`). Si un cliente pide `$top=50`, recibe 25 más un `@odata.nextLink`. El front ofrece 50 y 100 filas por página, así que esas opciones mostrarían 25 y la paginación saltearía registros. **A verificar** contra la API levantada; después, decidir si se sube el límite o se ajusta el front. |
| **Relación simple no vaciable** | No hay `DELETE .../Navegacion/$ref` para relaciones simples. Una vez asignada (ej. la marca de un grupo), solo se puede reemplazar, no quitar. Además, cambiarla a nulo no tiene efecto en el dominio. |
| **Borrado de entidades referenciadas** | No hay regla para borrar algo que otras entidades referencian (una Marca con grupos, un País con provincias). Según lo cargado en memoria, la referencia puede quedar en nulo o fallar con un 409 (registro relacionado con otros datos). |
| **Altas con relaciones no atómicas** | Crear una entidad con relaciones son varios pedidos (POST + `$ref`). Si falla un `$ref`, queda creada sin esa relación. |
| **Contrato: textos marcados como opcionales** | El contrato no refleja la obligatoriedad que imponen los validadores. |
| **Formato del 400** | El contrato declara `string[]`, pero en las rutas OData llega como `{ value: string[] }`. |

## Reglas de negocio sin definir

- **Duplicados**: no se impide repetir nombres (marcas, países), documentos de personas, patentes ni números de chasis.
- **Formatos**: no se validan la patente, el número de teléfono, el documento, el código postal (CPA) ni el código ISO de la moneda.
- **Teléfono como entero**: no admite prefijos internacionales, ceros iniciales ni números de más de 10 dígitos.
- **Textos con solo espacios**: hoy pasan la validación de "obligatorio".
- **Periodicidad de mantenimiento**: si una periodicidad `EsDefault` debe quedar sin modelo (hoy el modelo se ignora en las default), y si puede haber más de una periodicidad del mismo repuesto para el mismo modelo (hoy se usa la de menor Id).
- **Próximos mantenimientos**: si hace falta avisar por otros medios (email, notificaciones) o guardar el historial de avisos. Hoy solo se consultan.
- **Mantenimiento**: si el reparador debe trabajar en el taller del servicio.
- **Tipo de cambio**: si las monedas de origen y destino pueden ser iguales (la validación existe pero está desactivada) y el sentido del coeficiente.
- **EquipamientosAirbags / UbicacionesPieza**: si estos catálogos calculados se pueden modificar o borrar.
- **Avisos por repuesto o por pieza**: los próximos mantenimientos se controlan por repuesto. Si el usuario registra el cambio con un repuesto específico (un filtro de una marca determinada), el genérico recomendado sigue figurando como vencido. Con los repuestos genéricos de los datos iniciales se va a notar más. Falta decidir si un reemplazo debería contar para todos los repuestos de la misma pieza.
- **Códigos postales**: las localidades de los datos iniciales tienen el CPA vacío, aunque es obligatorio en las altas. Modificar una obliga a completarlo.
- **Vehículos usados sin historial**: al cargar un auto con años y kilómetros, casi todos los repuestos recomendados figuran como vencidos hasta registrar sus cambios. Es la regla definida en la 0.12.0, pero con las recomendaciones iniciales aparece desde el primer auto.

## Seguridad y operación

- **Ampliar los datos iniciales en bases con datos propios**: los datos iniciales usan Ids fijos. Si ya hay registros cargados por la API en una de esas tablas, una migración que agregue datos puede chocar con sus Ids y la API no arrancaría. Antes de publicar una ampliación, hay que revisar los Ids usados en las bases existentes. Vale también para actualizar a la 0.13.0.
- **Sin refresh token**: al vencer el token (8 h) hay que volver a iniciar sesión.
- **Cuentas de rol Usuario sin vínculo** creadas antes de la etapa 2: funcionan, pero no ven datos propios hasta que un administrador las vincule.
- **Rutas de log**: las rutas de los archivos de log son fijas de Windows (`c:\Logs\SiMaVeh`).
- **Ambiente productivo**: sin definir hosting, CORS ni certificados. Tampoco cómo obtener la IP real del cliente detrás de un proxy (encabezados reenviados): sin eso, el límite de intentos de login sería común a todos los clientes.
- **Paquetes con versión mayor nueva**, postergados con el [criterio de estabilidad](decisiones.md) del 2026-12-19:
  - Swashbuckle.AspNetCore.SwaggerUI 11 y Microsoft.OpenApi 3 (con Microsoft.OpenApi.OData 3.x): cuando se pase a .NET 11.
  - Microsoft.AspNetCore.OData 9.7 o posterior: antes hay que resolver que ignora el `Id` en el cuerpo de un PATCH, que la API debe rechazar con 400.
- **Búsquedas de texto sin distinguir mayúsculas**: con PostgreSQL, `$filter` distingue mayúsculas. **Sin definir** si se necesita una búsqueda insensible (por ejemplo, con `tolower` desde el front o con una collation en la base).

## Sin probar

- **Escrituras de punta a punta contra la base real** (altas, ediciones, bajas, `$ref`, altas desde el padre, con las cuentas de los dos roles). Están cubiertas por tests automáticos con base en memoria, pero no se probaron desde el front contra la base real (PostgreSQL desde la 0.11.0).


- **Fechas contra PostgreSQL real**: el arranque, las migraciones, los datos iniciales, el login y las secuencias de Id se verificaron contra el contenedor de desarrollo (2026-12-05). Las fechas (`timestamp without time zone`) solo se verificaron con tests sin conexión.
