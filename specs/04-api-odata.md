# 04 - API OData

## Rutas

| Ruta | Descripción | Sesión |
| --- | --- | --- |
| `/simaveh/<EntitySet>...` | Entidades del dominio (OData) | Requerida |
| `/simaveh/$metadata` | Contrato OData (CSDL) | Requerida |
| `/simaveh` | Documento de servicio: lista de entity sets y raíz del servicio (`@odata.context`) | Requerida |
| `/auth/...` | Sesión y cuentas ([05](05-seguridad.md), [07](07-cuentas.md)) | Según el endpoint |
| `GET /mantenimientos-proximos` | Próximos mantenimientos de los vehículos ([abajo](#próximos-mantenimientos)) | Requerida |
| `GET /version` | `{ aplicacion, version, build }` | No |
| `GET /openapi.json`, `GET /openapi.yaml` | Contrato OpenAPI 3.0 | No |
| `/swagger` | Swagger UI para explorar y probar el contrato | No |

La API redirige HTTP a HTTPS. En desarrollo corre en `https://localhost:44340` (IIS Express) o `https://localhost:5001` (Kestrel).

## Operaciones sobre entidades

Las 33 entidades exponen las mismas operaciones. Las respuestas son JSON OData (`application/json;odata.metadata=minimal`).

| Operación | Ruta | Resultado |
| --- | --- | --- |
| Listar | `GET /simaveh/Marcas` | 200, `{ "@odata.context", "value": [...] }` |
| Obtener | `GET /simaveh/Marcas(1)` | 200 con la entidad; 404 si no existe |
| Navegación | `GET /simaveh/Marcas(1)/Categorias`, `GET /simaveh/GruposModelo(3)/Marca` | 200 con la colección o la entidad relacionada |
| Propiedad suelta | `GET /simaveh/Provincias(1)/Nombre` | 200 con el valor |
| Crear | `POST /simaveh/Marcas` + JSON | 201 con la entidad creada (incluye el Id); 400 si no valida, si un enlace no es válido o si el cuerpo trae entidades anidadas o colecciones ([Relaciones](#relaciones)) |
| Crear desde el padre | `POST /simaveh/Automoviles(5)/ServiciosReparadores` + JSON | 201 con el hijo ya vinculado (y con las demás relaciones del cuerpo); 404 si el padre no existe o es ajeno. Solo para los tres casos de la [matriz](06-roles-y-propiedad.md#matriz-de-operaciones). |
| Reemplazar | `PUT /simaveh/Marcas(1)` + JSON completo | 204; 400 si la entidad resultante no valida, si un enlace no es válido, si el cuerpo trae entidades anidadas o colecciones o si el Id del cuerpo no coincide con el de la URL; 404 si no existe |
| Modificar | `PATCH /simaveh/Marcas(1)` + JSON parcial | 204 (solo cambia las propiedades enviadas); 400 si la entidad resultante no valida, si un enlace no es válido, si el cuerpo trae entidades anidadas o colecciones o si cambia el `Id` ("El Id no se puede modificar."), sin guardar nada; 404 |
| Borrar | `DELETE /simaveh/Marcas(1)` | 204; 404 si no existe; 409 si otras entidades lo referencian ([08](08-persistencia-y-operacion.md#borrado)) |

Claves:

- Numéricas: `Marcas(1)`.
- De texto, entre comillas simples: `Monedas('ARS')`, `EquipamientosAirbags('CALLNN')`, `UbicacionesPieza('IS')`.

## Relaciones

### En el cuerpo (`@odata.bind`)

Desde la 0.20.0, el alta y la edición (POST, PUT, PATCH y altas desde el padre) asignan las **relaciones simples** en el mismo cuerpo, con un enlace por relación:

```json
POST /simaveh/Provincias
{ "Nombre": "Córdoba", "Pais@odata.bind": "https://localhost:44340/simaveh/Paises(1)" }
```

- **Es atómico**: la entidad, sus valores y sus relaciones se guardan juntos. Si un enlace no es válido, apunta a un registro que no existe (o es ajeno) o la entidad resultante no cumple una regla, responde **400** y no se crea ni modifica nada.
- Las reglas que dependen de una relación se controlan en el alta: un Usuario con el tipo DNI y un número que no lo es, un tipo de cambio con la misma moneda de origen y destino, una provincia repetida en el país del enlace.
- El enlace sigue las mismas reglas que el de `$ref` (URL absoluta con la raíz del servicio, forma `<raíz>/Set(clave)`, tipo de la navegación o un derivado). Mensajes: "El enlace de '<navegación>' no es válido: ..." y "El enlace de '<navegación>' apunta a un registro que no existe.". Un enlace a un registro ajeno responde igual que uno inexistente, para no revelar si existe.
- Se pueden enlazar las mismas relaciones que admite el `PUT .../$ref` (columna "Asignación" de [02 - Dominio](02-dominio/README.md)). Las relaciones con personas siguen las reglas de propiedad: un Usuario solo enlaza a su propio Usuario ([06](06-roles-y-propiedad.md)).
- En un alta desde el padre, la relación con el padre la fija la ruta: si el cuerpo trae un enlace a esa misma navegación, prevalece el padre de la ruta.
- En el PUT, las relaciones que no vienen en el cuerpo se conservan (no se vacían); la entidad resultante, con ellas, se valida antes de guardar.
- **No van en el cuerpo** las entidades anidadas (`"Marca": { ... }`, 400 "Las entidades relacionadas no van en el cuerpo: 'Marca' se asigna con un enlace ('Marca@odata.bind') o con $ref.") ni las colecciones, tampoco como enlaces (`"Categorias": [ ... ]` o `"Categorias@odata.bind": [ ... ]`, 400 "Las colecciones no van en el cuerpo: los elementos de 'Categorias' se agregan con $ref."). Tampoco crean ni modifican nada.

### Con `$ref`

Las relaciones también se asignan aparte, entre entidades que ya existen. Las colecciones se modifican solo así:

| Operación | Ruta | Cuerpo | Resultado |
| --- | --- | --- | --- |
| Asignar una relación simple | `PUT /simaveh/GruposModelo(3)/Marca/$ref` | `{ "@odata.id": "<url absoluta de la Marca>" }` | 204 |
| Agregar a una colección | `POST /simaveh/Marcas(1)/Categorias/$ref` | `{ "@odata.id": "<url absoluta de la Categoría>" }` | 204 |
| Quitar de una colección | `DELETE /simaveh/Marcas(1)/Categorias(2)/$ref` | — | 204 |

- La URL de `@odata.id` es absoluta y usa la raíz del servicio que informa la propia API (el `@odata.context` de `GET /simaveh`), por ejemplo `https://localhost:44340/simaveh/Marcas(1)`.
- El enlace tiene que tener la forma `<raíz>/Set(clave)` y apuntar al tipo de la navegación (o a un derivado: un `Automoviles(5)` vale para la navegación `Vehiculo`). Un enlace relativo, mal formado, sin clave o a otro entity set responde **400**.
- Si la entidad o la relacionada no existe (o es ajena), responde 404. Si la navegación no admite esa operación, 501.
- **Asignar una relación simple valida la entidad resultante**, como el PATCH: si no cumple una regla que depende de esa relación (por ejemplo, asignar el tipo DNI a una persona con un número que no lo es, o la misma moneda como origen y destino), responde **400** con los mensajes del validador y no se asigna. Las reglas de datos que no se repiten también se controlan ([Errores](#errores)).
- **Las relaciones simples no se vacían**: una vez asignada, solo se reemplaza por otra. Es una decisión de diseño ([decisiones](decisiones.md)).
- Qué operaciones admite cada relación está en la columna "Asignación" de cada entidad ([02 - Dominio](02-dominio/README.md)).

## Opciones de consulta

Todas las colecciones admiten:

| Opción | Ejemplo | Notas |
| --- | --- | --- |
| `$filter` | `$filter=contains(tolower(Nombre),'peu')`, `$filter=Id eq 5` | Operadores OData estándar |
| `$orderby` | `$orderby=Nombre desc,Id` | |
| `$top` / `$skip` | `$top=25&$skip=50` | Paginación |
| `$count` | `$count=true` | El total viene en `@odata.count` |
| `$select` | `$select=Id,Nombre` | |
| `$expand` | `$expand=Marca,Categorias` | Un solo nivel de profundidad. No disponible en las entidades sin navegaciones (catálogos de tipos, Monedas, Fluidos, Aceites, EquipamientosAirbags, UbicacionesPieza). |

- `$search` no está habilitado.
- **Paginación del servidor**: las colecciones devuelven como máximo **25 elementos por respuesta**. Si hay más, la respuesta incluye `@odata.nextLink`. Un `$top` mayor a 25 devuelve igual 25, con el `@odata.nextLink` hacia el resto: el cliente tiene que seguirlo o pedir de a 25 como máximo. El límite se publica en el contrato, en cada operación que pagina (`x-simaveh-tamanio-pagina`, ver [Contrato OpenAPI](#contrato-openapi)). Se mantiene por decisión ([decisiones](decisiones.md)).
- `$expand` usa el nombre de la **propiedad de navegación** (`Categorias`), no el del entity set (`CategoriasMarca`).
- Las entidades de un tipo abstracto expandidas traen `@odata.type` con su tipo concreto (ej. `#SiMaVeh.Domain.Models.Reparador`).

## Errores

| Código | Cuándo | Cuerpo |
| --- | --- | --- |
| 400 | Validación del dominio, dato repetido, datos mal formados, entidades anidadas o colecciones en el cuerpo, enlace del cuerpo inválido o inexistente, Id del cuerpo distinto del de la URL, enlace de `$ref` inválido, opción de consulta inválida (`$filter`, `$orderby`, `$top`, ...), reglas de cuentas | `["mensaje", ...]`. Un enlace de `$ref` inválido responde "El enlace de la relación no es válido: ...". Una opción de consulta inválida, solo el mensaje de OData (en inglés), sin detalle interno. |
| 401 | Sin token, token vencido o inválido, sesión invalidada | Vacío. En el login, la lista con "Usuario o contraseña incorrectos." |
| 403 | El rol de la cuenta no puede hacer esa operación | Vacío |
| 404 | No existe, o es ajeno a la cuenta | Vacío |
| 409 | Borrar algo que otras entidades referencian: por ejemplo, una Marca que tiene grupos de modelo ([08](08-persistencia-y-operacion.md#borrado)) | `["No se puede borrar porque está relacionado con: grupos de modelo. Primero hay que quitar o reasignar esas relaciones."]`. Si lo rechaza la base (un caso que la verificación previa no vio), `["El registro está relacionado con otros datos: primero hay que quitar o reasignar esas relaciones."]` |
| 501 | Operación `$ref` no soportada para esa navegación | Vacío |
| 429 | Demasiados intentos de login desde la misma IP ([05](05-seguridad.md#login)) | `["Demasiados intentos de inicio de sesión. Esperá un momento y volvé a intentar."]`, con el encabezado `Retry-After` |
| 500 | Error inesperado | JSON: `["Se produjo un error inesperado. Consulte el log de SiMaVeh."]`. El detalle queda en el log. Si el cliente cortó el pedido, no se responde nada ni se registra como error. |

Los mensajes de validación de entidades son los de FluentValidation, con el nombre de la propiedad (ej. "'Nombre' no debería estar vacío."), salvo los de formato, que explican el formato esperado ("La patente tiene que tener el formato AAA123, AA123BB o ABC1234."). Los de seguridad y cuentas están en español y se listan en [05](05-seguridad.md) y [07](07-cuentas.md).

**Textos recortados**: los textos del cuerpo de un POST, PUT o PATCH se recortan al recibirlos (y la patente, el código postal y el código de moneda se pasan a mayúsculas) antes de validar y guardar. Un texto con solo espacios llega vacío y, si es obligatorio, se rechaza.

**Datos repetidos**: un alta o una edición que repite un dato que no se puede repetir ([02 - Dominio](02-dominio/README.md)) responde 400 con un mensaje por dato, sin guardar nada: `["Ya existe una marca con el nombre 'Peugeot'."]`. Se controla al guardar, así que vale también para las altas desde el padre y para los `$ref` que cambian el padre (una provincia que pasa a un país que ya tiene otra con su nombre). Se compara sin distinguir mayúsculas y con los datos de todos los usuarios. Una edición que no cambia el dato ni su padre no se controla: un duplicado que ya estaba en la base no impide editar lo demás. No hay índices únicos en la base.

**Un solo formato**: todo error con cuerpo (400, 401 del login, 409, 429 y 500) es una lista JSON de mensajes, `["mensaje", ...]`, con `Content-Type: application/json` y las tildes sin escapar. Vale igual en las rutas OData (sin `@odata.context` ni `value`) y fuera de ellas. El contrato lo declara con el esquema `ErroresValidacion`: en el 400 de las operaciones que validan un cuerpo, asignan un `$ref` o aceptan opciones de consulta, en el 409 del borrado de una entidad y en la respuesta `default` (500). Hasta la 0.15.0, en las rutas OData el 400 llegaba como `{ "@odata.context": ..., "value": [...] }`, el de un `$ref` inválido llegaba vacío y el de una opción de consulta inválida traía el stack trace.

## Próximos mantenimientos

`GET /mantenimientos-proximos[?vehiculoId=<Id>]` devuelve un arreglo JSON con el próximo mantenimiento de cada repuesto controlado de cada vehículo. Las reglas del cálculo están en [02 - Mantenimiento](02-dominio/mantenimiento.md#próximos-mantenimientos). No es OData: no admite `$filter`, `$top` ni paginación.

- **Qué vehículos**: los que ve la cuenta, igual que en `Automoviles` ([06](06-roles-y-propiedad.md#propiedad-qué-datos-ve-cada-cuenta)). Un Usuario, los suyos; el Administrador, todos. Una cuenta de rol Usuario sin persona vinculada recibe una lista vacía.
- **`vehiculoId`** (opcional): solo los de ese vehículo. Si no existe o es ajeno, 404.
- **Orden**: primero los vencidos, después los próximos y al final los que están al día. Dentro de cada estado, por días restantes y después por kilómetros restantes (lo que no tiene ese plazo va al final).
- **Cada elemento**:

| Campo | Contenido |
| --- | --- |
| `vehiculoId`, `vehiculo` | Id y patente del vehículo |
| `repuestoId`, `repuesto` | Id y código identificador del repuesto |
| `targetMantenimiento` | Nombre de lo que se mantiene (pieza, aceite o fluido), o `null` |
| `estado` | `Vencido`, `Proximo` o `AlDia` |
| `kilometrajeActual` | Mayor kilometraje conocido del vehículo |
| `sinHistorial` | `true` si nunca se reemplazó (se cuenta desde 0 km y la fabricación) |
| `kilometrajeUltimoReemplazo`, `fechaUltimoReemplazo` | Del último reemplazo, o `null` |
| `kilometrajeVencimiento`, `fechaVencimiento` | `null` si la periodicidad no tiene ese plazo. La fecha va sin hora (`2027-01-15`) |
| `kilometrosRestantes`, `diasRestantes` | Negativos si ya venció; `null` si la periodicidad no tiene ese plazo |

## Contrato OpenAPI

- `GET /openapi.json` (o `.yaml`) publica un contrato OpenAPI 3.0 con **todas** las operaciones que la API atiende. Se genera en tiempo de ejecución a partir de las rutas realmente registradas: no hay un archivo a mano que se pueda desactualizar.
- Cada operación protegida declara el esquema `bearer` y su respuesta 401. Las de escritura declaran además un 403 y la extensión **`x-simaveh-roles`**, con los roles que pueden ejecutarla:

  ```json
  "post": { "x-simaveh-roles": ["Administrador", "Usuario"], ... }
  ```

  El front deriva de ahí qué botones y pantallas muestra a cada rol. Así, los permisos se definen **en un solo lugar**: la API.
- Las operaciones de colección que paginan desde el servidor declaran el máximo de elementos por respuesta en la extensión **`x-simaveh-tamanio-pagina`**. Sale del mismo `[EnableQuery(PageSize = ...)]` que lo aplica:

  ```json
  "get": { "x-simaveh-tamanio-pagina": 25, ... }
  ```

- Las altas desde el padre aparecen como `POST /Padre({key})/Navegacion`.
- **Cuerpos de escritura**: el cuerpo de POST, PUT, PATCH y de las altas desde el padre de una entidad con relaciones simples es el esquema **`<Entidad>Escritura`** (por ejemplo `SiMaVeh.Domain.Models.ProvinciaEscritura`): `allOf` de la entidad y un objeto con una propiedad `"<Navegación>@odata.bind"` (`string`, `format: uri`, opcional) por cada relación simple, incluidas las heredadas. Las entidades sin relaciones simples (Marca, los catálogos) usan su esquema.
- **Errores**: el 400 se declara con el esquema `ErroresValidacion` (`string[]`) en las operaciones que validan un cuerpo (POST, PUT, PATCH y altas desde el padre), en las que asignan un `$ref` (POST y PUT) y en las que aceptan opciones de consulta. El DELETE de una entidad declara el 409 con el mismo esquema. La respuesta `default` (500) también lo usa, en lugar del error de OData que propone la conversión, que la API no responde ([Errores](#errores)).
- Las rutas de `/auth` y `/mantenimientos-proximos` están descritas a mano en el generador (no son OData).
- Exclusiones intencionales:
  - La forma duplicada con la clave como segmento (`/Provincias/{key}`).
  - Los `DeleteRef` sin implementar.
  - Los `$ref` sobre navegaciones que no los admiten.
- **Reglas de validación**: los esquemas de las entidades publican las reglas de sus validadores ([02 - Dominio](02-dominio/README.md)), para que un cliente valide lo mismo que la API antes de enviar. Salen de los validadores al generar el contrato, así que no hay una copia que mantener.

  | Regla del validador | En el esquema |
  | --- | --- |
  | Obligatoria (`NotNull`) | La propiedad deja de ser `nullable` |
  | Texto no vacío (`NotEqual("")`) | `minLength: 1` |
  | Mayor que / mayor o igual que un valor | `minimum`, con `exclusiveMinimum: true` si es estricta (ídem `maximum`) |
  | Largo máximo | `maxLength` |
  | Formato (`Matches`) | `pattern`, con el mensaje de la API en la extensión **`x-simaveh-mensaje-patron`** |
  | Se guarda en mayúsculas (patente, código postal, código de moneda) | Extensión **`x-simaveh-mayusculas: true`** en la propiedad: el cliente valida el formato sobre el valor en mayúsculas |
  | Comparación con otra propiedad | Extensión **`x-simaveh-comparaciones`** en la propiedad |
  | Al menos una de varias propiedades | Extensión **`x-simaveh-al-menos-uno`** en el esquema de la entidad |

  ```json
  "FechaFin": { "type": "string", "format": "date-time",
    "x-simaveh-comparaciones": [{ "operador": "mayorOIgual", "propiedad": "FechaInicio" }] }

  "x-simaveh-al-menos-uno": [{ "propiedades": ["Kilometros", "Dias", "Meses", "Anios"], "nombre": "Plazos",
    "mensaje": "La periodicidad tiene que indicar kilometros o un plazo de tiempo (dias, meses o anios)." }]
  ```

  - Operadores: `igual`, `distinto`, `menor`, `menorOIgual`, `mayor`, `mayorOIgual`. `nombre` es el que usa la API en el error; `mensaje`, su texto.
  - Cada esquema publica las reglas de las propiedades que declara. Las heredadas están en el esquema del tipo base (`allOf`), con las reglas del validador de ese tipo.
  - No se publican las reglas que no tienen forma en el esquema: las condicionales (`When`), los predicados (`Must`), los valores de las enumeraciones y las relaciones obligatorias (hoy desactivadas). Si se agrega una regla de esos tipos, el cliente no la conoce hasta que la API la rechaza.
  - Un texto con solo espacios cumple `minLength: 1`, pero la API lo recorta y lo rechaza: el cliente debería recortar antes de validar.
