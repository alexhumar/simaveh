# Decisiones

Registro de las decisiones de diseño y de negocio, con su motivo. Las más nuevas van arriba. Cada decisión nueva se agrega acá **con su fecha**, en el mismo cambio que la implementa.

Formato: **fecha — decisión**. Contexto, alternativa elegida y motivo. "Usuario" en el sentido de *quien decide* es el responsable del proyecto.

## 2026-12-28 — Instalación local con Docker (API 0.23.0)

El usuario quiere usar SiMaVeh como una aplicación de su PC: prenderla y tenerla disponible, sin levantar los proyectos de desarrollo.

- **Docker** (decisión del usuario): todo queda encapsulado, separado de desarrollo y portable a otro equipo. La alternativa era un servicio de Windows con PostgreSQL instalado, que consume menos y arranca sin iniciar sesión. Se aceptó que SiMaVeh dependa de Docker Desktop y esté disponible recién al entrar a Windows.
- **La API sirve el front**: un solo contenedor y un solo origen, sin CORS ni un proxy inverso que configurar.
- **Base limpia** (decisión del usuario): datos iniciales y cuenta de administrador, sin copiar la base de desarrollo.
- **Ventana propia** (decisión del usuario): un ícono que abre Edge en modo aplicación.
- **Se instala lo commiteado en `main`**, no la carpeta de trabajo: un cambio a medias no llega a los datos reales.
- **Backup diario en una carpeta local**: la necesidad es poco probable, pero el historial no se puede reconstruir. No va a OneDrive por defecto, porque subiría los datos a la nube sin haberlo decidido.

## 2026-12-28 — Operación configurable (API 0.22.0)

Figuraban como pendientes: las rutas de log eran fijas de Windows, y no había CORS ni manera de tomar la IP real del cliente detrás de un proxy. El usuario eligió que se configuren (2026-12-26); el hosting y los certificados siguen sin definir.

- **Carpeta de logs**: `Logs:Carpeta`. Por defecto, la carpeta `logs` junto a la API, en cualquier sistema operativo (antes, `c:\Logs\SiMaVeh`). El log interno de NLog va siempre a esa carpeta por defecto: NLog se configura antes de leer la de la aplicación.
- **CORS**: `Cors:Origenes`, la lista de orígenes permitidos. Vacía (por defecto), no hay CORS, como hasta ahora. Se permite cualquier método y encabezado, sin cookies (la sesión viaja en `Authorization`), y se expone `Retry-After`. No se acepta `*`: los orígenes se nombran uno por uno. Un origen con barra final o con ruta impide arrancar: nunca coincidiría con el que manda el navegador.
- **Encabezados reenviados**: `Proxy:Conocidos` (direcciones IP) y `Proxy:Redes` (CIDR). `X-Forwarded-For` y `X-Forwarded-Proto` se aceptan solo en los pedidos que llegan desde ellos; sin ninguno configurado se ignoran, porque cualquier cliente podría falsificarlos. Con eso, el límite de intentos de login cuenta por la IP real del cliente. Una IP que el cliente agrega al encabezado no se toma: se recorre de derecha a izquierda mientras la dirección anterior sea de un proxy de confianza.

## 2026-12-27 — Refresh token rotativo y token de acceso de 30 minutos (API 0.21.0)

Figuraba como pendiente ("Sin refresh token"): el token duraba 8 horas y al vencer había que iniciar sesión de nuevo. Acortarlo sin un refresco obligaba a loguearse a cada rato; alargarlo dejaba un token robado útil por más tiempo.

- **Refresh token rotativo** (decisión del usuario): el token de acceso pasa a durar **30 minutos** y la sesión se renueva con un token de refresco de **7 días**, que se canjea una sola vez. El front lo renueva solo.
- **Los 7 días cuentan desde el último uso** (confirmado por el usuario el 2026-12-27): cada refresco emite un token nuevo con el plazo completo, así que una sesión en uso no se corta. Se descartó un plazo absoluto desde el login: cortaría una vez por semana aunque se use todos los días.
- **Reuso = robo**: presentar un token ya canjeado revoca toda la sesión (la cadena de tokens), con un margen de 30 segundos para dos pestañas o un reintento. Así, si alguien roba un token, el primero de los dos que lo usa después corta al otro, y el dueño lo nota porque tiene que volver a entrar.
- **La cuenta manda**: el token de refresco guarda el security stamp. Si la cuenta se bloquea, cambia de rol, de persona o de contraseña, o se borra, la sesión no se renueva, igual que se corta el token de acceso.
- **Se guarda solo el hash**: una copia de la base no permite usar las sesiones.
- **Cerrar sesión revoca el refresco**. El token de acceso sigue valiendo hasta su vencimiento: con 30 minutos, no justifica una lista de tokens revocados.

## 2026-12-26 — Altas y ediciones atómicas: relaciones simples como enlaces en el cuerpo (API 0.20.0)

Figuraba como pendiente ("Altas con relaciones no atómicas"): crear una entidad con relaciones eran varios pedidos (POST y un `$ref` por relación). Si fallaba un `$ref`, la entidad quedaba creada sin esa relación, y las reglas que dependen de una relación (DNI, monedas distintas) recién se controlaban en el segundo pedido.

- **Enlaces en el cuerpo** (decisión del usuario): el alta y la edición (POST, PUT, PATCH y altas desde el padre) aceptan `Navegacion@odata.bind` en las relaciones simples, y todo se guarda junto. Si un enlace no es válido, no existe o es ajeno, o la entidad resultante no cumple las reglas, responde 400 y no se guarda nada. Ajusta la decisión de 2019 ("relaciones por `$ref`"): los enlaces sí van en el cuerpo; las entidades anidadas siguen rechazadas, porque crearían o modificarían otra entidad sin pasar por la matriz de acceso ni por sus validadores (la corrección de la 0.11.0).
- **Las colecciones siguen por `$ref`**: ni anidadas ni como enlaces. Agregar o quitar elementos es otra operación (y las N:M no son parte del alta).
- **Las mismas reglas que el `$ref`**: la forma del enlace, la propiedad (un Usuario solo enlaza a su Usuario y a lo suyo; lo ajeno responde como inexistente, para no revelar si existe) y el método de relación del dominio, así los dos lados quedan consistentes. En el alta desde el padre prevalece el padre de la ruta.
- **El PUT valida la entidad resultante** (corrección encontrada al implementarlo): validaba solo el cuerpo, sin las relaciones que la entidad ya tenía, así que un PUT podía dejar un número que no es DNI en una persona con tipo DNI. Ahora reemplaza los valores, asigna los enlaces y valida la entidad antes de guardar, como el PATCH.
- **El validador es el del tipo real** (corrección): con los proxies de EF, el contenedor resolvía el validador de un tipo base (el de `Vehiculo` para un `Automovil`), y un PATCH o un `$ref` podía saltear las reglas del tipo concreto.
- **Contrato**: los cuerpos de escritura son esquemas `<Entidad>Escritura`, la entidad más un enlace opcional por relación simple, así el front genera los tipos sin escribirlos a mano.
- **Relaciones obligatorias**: con el alta en un pedido, los validadores ya podrían exigir relaciones. No se decidió cuáles: queda en [pendientes](pendientes.md).

## 2026-12-26 — Reglas que dependen de una relación, periodicidades sin repetir y catálogos calculados de solo lectura (API 0.19.0)

Figuraban como pendientes ("Tipo de cambio", "Periodicidad de mantenimiento" y "EquipamientosAirbags / UbicacionesPieza"). Además, al validar el DNI según el tipo de documento (0.18.0) quedó a la vista que asignar una relación por `$ref` no validaba nada: una persona con un número que no es DNI podía pasar a tener tipo DNI.

- **El `$ref` valida la entidad resultante**, como el PATCH (implementación de la regla de abajo): las reglas que dependen de una relación solo se pueden controlar cuando la relación se asigna, porque los cuerpos no llevan relaciones. Si no es válida, 400 con los mensajes y no se asigna nada. Se valida con el validador del tipo real de la entidad (un `Automovil` asignado por la navegación de `Vehiculo` usa el de automóvil).
- **Tipo de cambio: monedas distintas** (decisión del usuario). Se reactiva la regla, que estaba comentada porque las monedas llegan de a una por `$ref`: se controla cuando están las dos. El coeficiente es "1 de origen = coeficiente de destino", la lectura del nombre.
- **Periodicidad: la de por defecto no lleva modelo y no hay repetidas** (decisión del usuario): una por repuesto y modelo, y una por defecto por repuesto. La primera es del validador; las de no repetir, de `VerificadorUnicidad`, que suma reglas entre relaciones. Se controlan cuando las relaciones están asignadas. Los datos iniciales cumplen (son 25 por defecto, de repuestos distintos y sin modelo). En una base con repetidas de antes, el cálculo sigue usando la de menor Id.
- **Airbags y ubicaciones de pieza, solo lectura** (decisión del usuario): el Id sale de los datos y la base trae todas las combinaciones, así que crear, modificar o borrar no tiene sentido (modificar sería convertirlo en otra combinación). La matriz de acceso no le da la escritura a ningún rol (403), y el contrato publica `x-simaveh-roles: []`, así que el front no ofrece esas acciones. Se siguen asignando a los modelos y las piezas.

## 2026-12-26 — Datos limpios: recorte, formatos, teléfono como texto y sin duplicados (API 0.18.0)

Figuraban como pendientes ("Duplicados", "Formatos", "Teléfono como entero", "Textos con solo espacios" y "Códigos postales"): un texto con solo espacios pasaba como obligatorio, se podían repetir nombres, documentos y patentes, no se validaba ningún formato, el teléfono era un entero, y el CPA era obligatorio aunque las localidades iniciales no lo tenían.

- **Recortar al recibir** (decisión del usuario): la API recorta los textos del cuerpo antes de validar y guardar, así que "   " llega vacío y se rechaza. Se descartó una regla "no solo espacios" en cada validador: guardaría igual los espacios de más, y el control de duplicados tendría que ignorarlos.
- **No se repiten** (decisión del usuario), sin distinguir mayúsculas: los nombres de los catálogos (marcas, países, monedas, categorías de marca y tipos), los de provincias, partidos, localidades y grupos de modelo dentro de su padre, el documento (tipo y número), la patente y el número de chasis. El documento se controla entre los usuarios y entre los reparadores por separado: un reparador puede ser también usuario (supuesto del implementador, a confirmar).
- **El control es de la API, no de la base**: lo hace `VerificadorUnicidad` al guardar, así que cubre altas, ediciones, altas desde el padre y `$ref`, y responde 400 con un mensaje que nombra el dato. No hay índices únicos: una base con duplicados no podría migrar. Por lo mismo, una edición que no toca el dato no se controla. Se compara con los datos de todos los usuarios: una patente repetida se rechaza aunque el auto sea de otro, y el mensaje solo dice que existe.
- **Formatos** (decisión del usuario): patente argentina vieja, Mercosur o uruguaya; código postal CPA o de 4 o 5 dígitos, y **opcional** (las localidades iniciales no lo tienen); código de moneda ISO de tres letras; DNI de 7 u 8 dígitos (los demás tipos de documento, libres). La patente, el código postal y el de moneda se guardan en mayúsculas. El contrato publica los formatos como `pattern`, con el mensaje de la API.
- **El teléfono pasa a texto** (decisión del usuario): `+` opcional, dígitos y espacios o guiones, hasta 20 caracteres. La migración convierte los números cargados.
- **Los datos iniciales cumplen las reglas**: tenían 2 marcas repetidas con otras mayúsculas y 10 localidades repetidas en el mismo partido. Se quitan, y lo que las referencie pasa a la fila que queda (decisión del usuario, en lugar de dejarlas como excepción).

## 2026-12-26 — Algo referenciado no se borra, y el 409 dice qué lo bloquea (API 0.17.0)

Figuraba como pendiente ("Borrado de entidades referenciadas"): no había regla para borrar algo que otras entidades referencian. Las relaciones 1:N usaban la regla por defecto de EF (`ClientSetNull`). Si los dependientes no estaban cargados, la base rechazaba el borrado con un 409 genérico. Si alguno estaba cargado (lazy loading), EF le ponía la referencia en nulo antes de borrar y quedaba huérfano, por ejemplo provincias sin país. Al relevarlo apareció otro caso: borrar un Usuario vinculado a una cuenta dejaba la cuenta apuntando a un Usuario inexistente, porque la cuenta está en el contexto de Identity, sin clave foránea.

- **Rechazar siempre** (decisión del usuario): ni cascada ni nulos en las relaciones 1:N. Para borrar hay que quitar o reasignar antes lo relacionado. Se descartó la cascada en los datos propios (borrar un automóvil con todo su historial) y en los catálogos (un país con sus provincias, partidos y localidades): se pierden datos con un solo clic. Los vínculos N:M se siguen quitando solos, porque no dejan huérfanos.
- **El 409 dice qué lo bloquea** (decisión del usuario): "No se puede borrar porque está relacionado con: grupos de modelo, neumáticos. ...". La API lo verifica antes de borrar, a partir de las relaciones del modelo de EF. Así el resultado no depende de lo que esté cargado y se puede probar sin la base real. Cuentan también los datos de otros usuarios (solo se nombra el tipo).
- **Respaldo en EF y en la base**: las relaciones 1:N pasan a `ClientNoAction` (EF no les pone nulo a los dependientes cargados) y las claves foráneas siguen en `NO ACTION`. El esquema no cambia y no hace falta migración.

## 2026-12-20 — Un solo formato de error: la lista de mensajes (API 0.16.0)

Figuraba como pendiente ("Formato del 400"): el contrato declaraba el 400 como `string[]`, pero en las rutas OData el formateador de OData lo envolvía en `{ "@odata.context": ..., "value": [...] }`. Fuera de OData (`/auth`), el 409 y el 500 ya eran la lista simple, así que el front aceptaba las dos formas. Al relevarlo aparecieron dos casos más: el 400 de un enlace de `$ref` inválido llegaba sin cuerpo, y el de una opción de consulta inválida (`$filter`, `$top`) llegaba como error de OData con el tipo de excepción y el **stack trace**, también en producción.

- **Lista simple en todo** (decisión del usuario): todo error con cuerpo es `["mensaje", ...]`. Lo aplica un filtro global de MVC (`FiltroFormatoErrores`), que convierte cualquier 400 y, para que no tenga que acordarse cada acción, también corre cuando otro filtro corta el pedido. El middleware de excepciones escribe el 409 y el 500 con el mismo `ResultadoErrores`. Se descartó adaptar el contrato al envoltorio de OData: dejaba dos formatos según la ruta.
- **El `$ref` inválido explica el motivo y la consulta inválida responde solo el mensaje de OData** (decisión del usuario). El detalle interno queda fuera de la respuesta. El mensaje de OData sigue en inglés: traducirlo exigiría reconocer cada error del parser.
- **Todo declarado en el contrato** (misma decisión): el 400 también en los `$ref` y en las operaciones con opciones de consulta, y la respuesta `default` con la lista, en lugar del error de OData.

## 2026-12-20 — El tamaño de página se publica en el contrato (API 0.15.0)

Figuraba como pendiente: las colecciones devuelven a lo sumo 25 elementos por respuesta y un `$top` mayor recibe 25 más un `@odata.nextLink`. La suite `simaveh-e2e` lo confirmó (defecto D-004: el listado del front con 50 filas salteaba registros), y el front pasó a ofrecer 10 y 25 filas (UI 0.8.0, decisión del usuario entre subir el límite o limitar el listado).

- **Se mantiene el límite de 25.** Acota el tamaño de las respuestas y la carga de la base, y el front ya se adaptó.
- **El límite se publica en el contrato** (decisión del usuario), en la extensión `x-simaveh-tamanio-pagina` de cada operación que pagina. Sale del mismo atributo `[EnableQuery(PageSize = ...)]` que lo aplica. Así, el front toma de ahí las filas por página y el tamaño de sus pedidos en tanda, en lugar de tener el 25 escrito a mano. Si el límite cambia, el front se ajusta al regenerar su cliente.

## 2026-12-20 — Reglas de validación en el contrato (API 0.14.0)

El front solo conocía las reglas que el contrato expresaba (tipos y rangos de enteros). Las demás (textos obligatorios, mínimos, largos, la fecha de fin de un servicio, los plazos de la periodicidad) las rechazaba la API recién al guardar. Además, el contrato marcaba como opcionales todos los textos (pendiente "Contrato: textos marcados como opcionales").

- **Las reglas salen de los validadores** (decisión del usuario), al generar el contrato (`DescriptorReglasValidacion`). Se descartó copiarlas a mano en el front: se desactualizarían.
- **Las reglas entre campos también van al contrato** (decisión del usuario), como extensiones propias: `x-simaveh-comparaciones` (comparación con otra propiedad) y `x-simaveh-al-menos-uno` (al menos una de varias propiedades). JSON Schema no tiene una forma simple de expresarlas que los generadores de clientes entiendan.
- **Para que una regla se pueda publicar, tiene que ser declarativa**. Por eso la de los plazos pasa de un `Must` (un predicado opaco) a la regla propia `AlMenosUno`, que declara sus propiedades, y los plazos dejan el `When(HasValue)`: las comparaciones de FluentValidation ya dan por válido un valor nulo. La validación de la API no cambia.
- Las reglas condicionales, los predicados y las relaciones obligatorias no se publican. Ver [04 - API OData](04-api-odata.md#contrato-openapi).

## 2026-12-20 — Las relaciones simples no se vacían

Figuraba como pendiente: no hay `DELETE /Set(k)/Navegacion/$ref` para las relaciones simples, así que una relación asignada (ej. la marca de un grupo de modelo) solo se puede reemplazar, y en las unidireccionales `Cambiar(null)` no tiene efecto. Al analizarlo, vaciarlas no tiene sentido en este dominio.

- **Solo se reemplazan, por diseño** (decisión del usuario). No es una operación que falte.
- **Las bidireccionales son de pertenencia** (Provincia → País, Partido → Provincia, Localidad → Partido, Automóvil → Usuario, Servicio → Vehículo, Mantenimiento → Servicio, Teléfono → Persona). Vaciarlas deja un registro huérfano y, en las de propiedad, el Usuario deja de verlo. Por lo mismo, las colecciones 1:N tampoco tienen `DELETE $ref`: solo se pueden quitar elementos de las N:M, y eso no deja huérfanos.
- **Las unidireccionales son clasificaciones** (Grupo → Marca, Dirección → Localidad, Tipo de cambio → monedas, Pieza → ubicación, ...) que conceptualmente son obligatorias. Que la base acepte `null` viene del alta en dos pasos (POST y después `$ref`, ver [02 - Dominio](02-dominio/README.md)), no de una regla del dominio.
- Por eso `Cambiar(null)` conserva la referencia a propósito en las unidireccionales. En las bidireccionales, `Cambiar(null)` solo lo usa `Quitar` del padre, para mantener los dos lados consistentes.
- Hoy ninguna relación está definida como opcional. Si alguna lo pasa a ser (ej. el reparador de un mantenimiento), se agrega su `DELETE $ref` en ese momento.

## 2026-12-19 — Catálogos iniciales (API 0.13.0)

Los modelos, repuestos, periodicidades y talleres solo los puede crear el Administrador, y la base no traía ninguno: un usuario nuevo no podía elegir el modelo de su auto ni recibir avisos. El usuario pidió cargar la mayor cantidad posible de valores para que el sistema arranque listo para usar.

- **Un modelo por motorización** (decisión del usuario): `Gol Trend 1.6 nafta`. La motorización define las recomendaciones.
- **Repuestos genéricos, recomendados en cada modelo** (decisión del usuario), con una periodicidad default. Así los avisos funcionan desde el primer auto.
- **CABA y Uruguay** (decisión del usuario). No se agregan otros países limítrofes. Uruguay no tiene partidos: se carga uno por departamento, con su mismo nombre, para respetar la jerarquía.
- **Entidades reparadoras genéricas, neumáticos por medida, kits de service y combustibles por modelo** (decisión del usuario).
- **La motorización no es una propiedad del dominio**: es un dato interno de la carga. Agregarla al modelo cambiaría el contrato, y hoy nadie la consulta.
- **No se recomienda la correa de distribución**: muchos motores usan cadena y el aviso sería falso.
- **Lo que no se pudo confirmar no se carga**: presiones, airbags y aceite por modelo, y las motorizaciones sin evidencia en el registro automotor o en otra fuente pública. Ver [de dónde salen los datos](03-datos-iniciales.md#de-dónde-salen-los-datos).

## 2026-12-19 — Actualización conservadora de los paquetes (API 0.12.2)

Los paquetes con versión mayor nueva habían quedado postergados al pasar a .NET 10. El usuario pidió abordarlos paso a paso, **quedándose en .NET 10** y solo con versiones que demuestren estabilidad.

- **Criterio para elegir versiones**: línea mayor con más de 6 meses, versión con más de 60 días publicada, sin vulnerabilidades conocidas y con soporte alineado a .NET 10. Ante la duda, no se actualiza.
- **NLog 6.2.2**. Los archivos de log conservan el nombre, la rotación diaria y los 30 días de historia.
- **FluentValidation 12.2.0, con un filtro propio** en lugar de `FluentValidation.AspNetCore`, que está en desuso y no tiene versión para la 12. Las respuestas no cambian. Descartado: `SharpGrip.FluentValidation.AutoValidation`, la alternativa que sugiere la documentación, porque es de un tercero y tiene una sola versión para .NET 10.
- **OData 9.5.0** (con `Microsoft.OData.Core` 8.4.4). Reemplaza a la 8.4.1, que se había tomado recién publicada. Dos cambios visibles, sin efecto en los clientes: las tildes de los mensajes de error en JSON van sin escapar (`debería` en lugar de `deber\u00eda`) y `$metadata` escribe `Scale="variable"` en minúscula.
- **Microsoft.OpenApi 2.12.2** (con `Microsoft.OpenApi.OData` 2.2.1). El soporte de la 1.x venció en noviembre de 2026. El contrato sigue siendo OpenAPI 3.0 y el cliente que genera el front es idéntico.
- **Sube solo el parche** (0.12.2, decisión del usuario): no hay funcionalidad nueva ni cambia lo que usan los clientes del contrato.
- **No se actualizaron**, por el criterio anterior:
  - .NET 11, EF Core 11 y Npgsql 11: decisión del usuario.
  - Swagger UI 11 y Microsoft.OpenApi 3: están alineadas con ASP.NET Core 11.
  - OData 9.7 y `Microsoft.OData.Core` 8.5: recién publicadas. Además, la 9.7.1 ignora sin avisar el `Id` en el cuerpo de un PATCH, y la API tiene que responder 400.
  - OData 10: en versión preliminar.

## 2026-12-10 — Correcciones de la suite e2e (API 0.12.1)

Defectos que encontró la suite de tests end-to-end (`simaveh-e2e/specs/defectos.md`, D-001 a D-003); el usuario pidió corregirlos.

- **`$ref` de `Marcas(k)/Categorias` y de `ServiciosReparadores(k)/Vehiculo`** (corrección). Respondían 501: el controller comparaba la navegación con el nombre del entity set (`CategoriasMarca`) o con el de la colección (`Vehiculos`) en lugar del nombre de la navegación.
- **Borrar un registro referenciado responde 409** (corrección), con "El registro está relacionado con otros datos: primero hay que quitar o reasignar esas relaciones.". Antes, la violación de la clave foránea llegaba al middleware como un error inesperado (500), sin decir el motivo. Se trata en el middleware de excepciones, así vale para cualquier escritura que la base rechace por una clave foránea.

## 2026-12-07 — Próximos mantenimientos (API 0.12.0)

Una de las funciones centrales del sistema: avisar qué repuestos de cada vehículo están vencidos o por vencer, según el kilometraje, los reemplazos hechos y la periodicidad de cada repuesto. Las reglas las eligió el usuario entre alternativas.

- **Periodicidad: kilómetros o tiempo, lo que ocurra primero.** Los cuatro plazos pasan a ser opcionales, con al menos uno, y el plazo de tiempo es la suma de años, meses y días. Antes los cuatro eran obligatorios y mayores a cero, así que no se podía cargar "10.000 km o 6 meses". Descartados: mantener los cuatro obligatorios (carga incómoda) y avisar solo por kilómetros.
- **Periodicidad aplicable**: la del modelo del vehículo y, si no hay, la `EsDefault`.
- **Qué repuestos se controlan**: los recomendados para el modelo, más los que ya se le reemplazaron al vehículo (un kit cuenta como cada uno de sus repuestos). Descartados: solo los ya reemplazados (no avisaría del primer cambio) y todos los que tengan periodicidad (avisaría de piezas que no corresponden al vehículo).
- **Sin reemplazo previo, se cuenta desde 0 km y la fabricación** (1 de enero del año de fabricación), marcado como "sin historial". Descartado: no calcular nada para esos repuestos.
- **Kilometraje actual: el mayor entre el del vehículo y el de sus servicios**, para que un servicio cargado con más kilómetros no deje el aviso desactualizado. Con la decisión siguiente casi siempre coinciden; la diferencia queda para los kilometrajes corregidos a mano.

### El servicio reparador actualiza el kilometraje del vehículo

Resuelve el pendiente "si el kilometraje del servicio debe actualizar el del vehículo". Reglas elegidas por el usuario:

- **Solo sube**: si el servicio tiene más kilómetros, el vehículo pasa a tenerlos; si tiene menos, no cambia. Descartado: tomar siempre el del servicio más reciente, que podía bajar el odómetro.
- **Sin validar coherencia entre servicios** (fecha contra kilómetros), para no bloquear la carga de historial desordenado ni la corrección de errores en cualquier orden. Descartado: rechazar servicios incoherentes.
- **El kilometraje del vehículo se puede corregir a mano**, incluso por debajo del de sus servicios. Descartado: rechazarlo, que obligaba a corregir primero el servicio.
- **Los datos existentes se corrigen con una migración** (`KilometrajeDesdeServicios`): cada vehículo pasa a tener, como mínimo, el mayor kilometraje de sus servicios. No tiene reversión, porque no se guarda el valor anterior.
- Se aplica en un único lugar, al guardar (`SiMaVehContext.SaveChanges`), y no en cada endpoint. Así cubre el alta suelta y desde el automóvil, PUT, PATCH y el `$ref` del vehículo.
- **"Próximo" a 1.000 km o 30 días**, configurable. Descartados: un porcentaje del intervalo y solo ordenar sin umbral.
- **Se calcula en cada consulta**, sin guardar avisos ni procesos en segundo plano. Se muestra en el panel de inicio del front. Emails y notificaciones quedan fuera de alcance.
- **Endpoint fuera de OData** (`GET /mantenimientos-proximos`), como `/auth`: el resultado no es una entidad del modelo, y el generador del contrato solo describe rutas OData de entidades. Respeta los mismos filtros de propiedad que el resto.

## 2026-12-05 — Revisión final de la API (API 0.11.0)

En la revisión general aparecieron tres defectos, que se corrigen, y cuatro mejoras, que el usuario eligió incluir.

- **Los cuerpos no admiten relaciones** (corrección). OData 8 deserializa entidades anidadas y enlaces `@odata.bind`. Con eso, un Usuario podía crear un `ModeloVehiculo` dentro de su automóvil, o modificar uno compartido con un PATCH anidado, sin pasar por la matriz de acceso ni por los validadores. Ahora esos cuerpos responden 400. Así se cumple lo decidido en 2019: las relaciones van por `$ref`. Se rechazan al deserializar, en un solo lugar, en lugar de controlarlo en cada acción.
- **PATCH valida la entidad resultante** (corrección). La validación automática veía el `Delta`, que no tiene validador, y aceptaba cualquier valor (por ejemplo, una patente vacía). Tampoco se puede cambiar el `Id` (antes respondía 500).
- **Los enlaces de `$ref` se verifican** (corrección). Antes se tomaba la clave sin mirar el entity set: un enlace a `Paises(1)` asignaba la Marca 1. Un enlace mal formado o sin clave respondía 500. Ahora los dos casos responden 400.
- **500 en JSON** (mejora elegida por el usuario): con el mismo formato que los demás errores (lista de mensajes). Las cancelaciones del cliente no se registran como error.
- **Límite de intentos de login por IP** (mejora elegida por el usuario): 10 por minuto, configurable. Sin límite, cualquiera podía bloquear la cuenta del administrador indefinidamente con 5 intentos fallidos cada 5 minutos.
- **Logs de Microsoft desde Info** (mejora elegida por el usuario): el archivo general registraba cada consulta de EF Core y el detalle interno de ASP.NET Core.
- **Limpieza** (mejora elegida por el usuario): se quitaron constantes y métodos sin uso, y PUT busca la entidad una sola vez.

## 2026-12-05 — .NET 10 y PostgreSQL (API 0.11.0)

- **.NET 10 (LTS)** (pedido del usuario). .NET 8 y .NET 9 quedaron sin soporte el 10/11/2026. .NET 10 tiene soporte hasta noviembre de 2028; .NET 11 es de soporte estándar (STS).
- **PostgreSQL en lugar de MySQL / MariaDB** (decisión del usuario). Pomelo, el proveedor de MySQL / MariaDB, no publicó versión para EF Core 10: la última (9.0.0) exige EF Core 9, que tampoco tiene soporte. El usuario descartó quedarse en EF Core 9. Alternativas descartadas:
  - el fork comunitario de Pomelo (Microting), por depender de un tercero no oficial;
  - el proveedor de Oracle (MySql.EntityFrameworkCore), que no soporta MariaDB oficialmente.
  
  Npgsql es un proveedor de primer nivel que sale con cada versión de EF Core.
- **Migraciones reiniciadas**: una migración inicial por contexto (dominio e Identity), posible porque la aplicación no está en producción. Elimina las diferencias del snapshot de EF Core 5. Desde EF Core 9, esas diferencias impedían aplicar las migraciones al iniciar. Un test verifica que el modelo no tenga cambios sin migrar.
- **Fechas sin zona horaria** (`timestamp without time zone`): se conserva el comportamiento del `datetime` de MySQL sin cambiar el dominio. Npgsql, por defecto, exige fechas UTC.
- **Secuencias sincronizadas después del seed**: PostgreSQL no avanza la secuencia de Id al insertar datos iniciales con Id fijos. Cada migración con seed la lleva al mayor Id, y un test lo verifica.
- **Las comparaciones de texto distinguen mayúsculas** (comportamiento por defecto de PostgreSQL). No se agregó una collation insensible: la aplicación no está en producción y las collations no deterministas de PostgreSQL no admiten `LIKE` (`contains` de OData).
- **Se quitó el log a la tabla `Log`**: nunca funcionó (no estaba el proveedor instalado y la tabla no la creaban las migraciones).
- **La cadena de conexión con contraseña sale de `appsettings.json`**: fuera de desarrollo se configura con una variable de entorno, como la clave JWT (las user-secrets solo se cargan en el entorno Development).
- **PostgreSQL de desarrollo en Docker Compose** (`compose.yaml`, pedido del usuario), por ser lo más práctico. La credencial de desarrollo es fija: `simaveh-usr` / `simaveh`. El usuario aceptó que no es segura, para simplificar el desarrollo. Va versionada en `compose.yaml` y en `appsettings.Development.json`, que solo se usa en desarrollo: es la excepción a la regla anterior. En otros ambientes la contraseña sigue yendo en variables de entorno.
- **Hosting con `WebApplication.CreateBuilder`** (decisión del usuario, en la revisión de cierre de la etapa): `Program` con top-level statements reemplaza a `Startup`. La configuración de MVC/OData y el pipeline HTTP pasan a extension methods de composición (`AgregarApi`, `UsarPipelineApi`) que comparten `Program` y el host de tests, como ya pasaba con la seguridad. Motivo: las dos copias ya habían divergido (los tests no pasaban por el middleware de excepciones).
- **Script de datos de ejemplo reescrito para PostgreSQL** (decisión del usuario), en lugar de eliminarlo: sirve para cargar datos de prueba desde un cliente SQL. Se eliminó el script de la tabla `Log` (solo MySQL, sin uso).
- **Paquetes con versión mayor nueva que no exige .NET 10, postergados**: OData 9 (con Microsoft.OpenApi.OData 3.x), NLog 6 y Swashbuckle UI 11. Ver [pendientes](pendientes.md).

## 2026-12-05 — Página de inicio en desarrollo

- **Al iniciar en desarrollo se abre Swagger UI (`/swagger`) en lugar de `/simaveh`** (pedido del usuario). Desde la etapa 1 de roles, `/simaveh` exige sesión y el navegador recibía un 401. Swagger UI es anónimo y permite hacer el login y probar la API. Es solo configuración de arranque (`launchSettings.json`, `.vscode/launch.json`); la API no cambia.

## 2026-12-04 — Etapa 2 de roles (API 0.10.0)

- **Cada Usuario ve y gestiona solo lo suyo.** El filtrado se resuelve en la API, con filtros globales por cuenta en EF Core, en lugar de chequeos en cada endpoint. Un solo mecanismo cubre listas, `$expand`, navegaciones, búsquedas por clave y `$ref`.
- **Lo ajeno responde 404, no 403.** Así no se revela que el registro existe.
- **Altas desde el padre** (elegida por el usuario, entre las alternativas "crear desde el padre" y "alta suelta + `$ref`"). Servicios, mantenimientos y teléfonos del rol Usuario se crean con `POST /Padre(k)/Navegacion` y nacen vinculados. Motivo: con un alta suelta, el registro queda sin dueño entre los dos pedidos y su creador no lo vería.
- **El dueño del automóvil lo asigna la API** cuando lo crea un Usuario: no lo elige.
- **Teléfonos de reparadores visibles en solo lectura** para el rol Usuario (decisión del usuario). No ve los teléfonos de otros usuarios.
- **Vínculo obligatorio** de las cuentas de rol Usuario (decisión del usuario: "vincular al crear"). El administrador elige una persona existente o crea una nueva en el mismo paso. Si la cuenta falla, se borra la persona creada (compensación entre contextos).
- **`ValidadorVehiculo` deja de exigir `ModeloVehiculo` y `Usuario`** (decisión del usuario: "comentarlas como las demás"). Exigirlos hacía imposible crear un automóvil, porque las relaciones se asignan después del alta. El dueño igual queda garantizado para el rol Usuario.
- **`Persona` sin filtro en la base**: EF no puede traducir `p is Usuario` en consultas sobre `Reparador`. La regla "un Usuario ve solo su propio Usuario" la aplica la API en el filtro de propiedad.
- **Sin implementación por defecto del alcance de datos** en DataAccess: si falta el registro, la API falla en lugar de mostrar todo.

## 2026-12-02 — Etapa 1 de roles (API 0.9.0 / 0.9.1)

- **ASP.NET Identity + JWT** para autenticación (decisión del usuario). Las cuentas usan un contexto propio en la misma base, sin tocar el modelo del dominio.
- **Dos roles: Administrador y Usuario.**
  - Los catálogos los consulta cualquier cuenta y solo el Administrador los modifica.
  - Las entidades compartidas (talleres, reparadores, geografía, monedas) también son solo del Administrador.
  - La clasificación de entidades la confirmó el usuario.
- **Implementación en dos etapas** (decisión del usuario): primero los permisos por entidad y después el filtrado por dueño.
- **Las cuentas las crea un administrador**: no hay registro abierto.
- **Cuenta inicial `admin` / `admin`** (pedido del usuario: "no es lo más seguro, pero por ahora por fines prácticos"). Se marca para cambiar la contraseña y la API deja un aviso en el log.
- **Login por nombre de usuario**, no por email.
- **Permisos publicados en el contrato** (`x-simaveh-roles`): la API es la única fuente de los permisos y el front los deriva.
- **La sesión se corta al instante** ante bloqueo, borrado, cambio de rol o de contraseña (security stamp en el token), en lugar de esperar al vencimiento.
- **La clave JWT nunca va en `appsettings`**. Se valida al iniciar y, sin ella, la API no arranca (salvo en desarrollo, donde se genera una efímera).
- **Priorizar clases inyectables sobre `static`** (pedido del usuario). Quedó como skill del repositorio: `diseno-clases-csharp`.

## 2026-11-21 — Contrato y calidad (API 0.8.x)

- **Contrato OpenAPI generado en tiempo de ejecución** a partir de las rutas registradas: no puede quedar desactualizado. El front versiona una copia y genera su cliente desde ahí.
- **Igualdad de entidades por identidad** (mismo tipo y mismo Id). Los duplicados por atributos se validan aparte.
- **Correcciones de datos iniciales con migraciones SQL escritas a mano**, para no arrastrar diferencias del snapshot de EF Core 5. (Superada en la 0.11.0: se reiniciaron las migraciones.)
- **SemVer** con la versión en un solo archivo para toda la solución.

## 2019–2020 — Diseño original

- **API OData** sobre ASP.NET Core, con un controller genérico por entidad.
- **Relaciones por `$ref`**: los cuerpos de alta y modificación no llevan relaciones (2019-02-04). Desde la 0.20.0 las relaciones simples van también en el cuerpo, como enlaces (decisión del 2026-12-26). Por eso las validaciones de relaciones obligatorias se dejaron comentadas *"hasta poder ingresarlos en un único request"*.
- **Claves calculadas** para `UbicacionPieza` (2019-01-31) y `EquipamientoAirbags`: el Id describe la combinación.
- **Moneda con el código ISO como clave.**
- **Límite de resultados desde el servidor** (2019-01-29): las colecciones paginan de a 25.
- **Setters de navegación públicos** (2020-05-10): OData no funciona con setters protegidos. La consistencia de las relaciones se mantiene con los métodos `Cambiar` / `Agregar` / `Quitar` del dominio.
- **Datos iniciales con fixtures** y migraciones (2020-05): geografía de Argentina y Uruguay, monedas, marcas y catálogos.
