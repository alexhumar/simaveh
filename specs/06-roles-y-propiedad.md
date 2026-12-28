# 06 - Roles y propiedad

## Roles

| Rol | Descripción |
| --- | --- |
| **Administrador** | Sin restricciones: ve y gestiona todas las entidades de todos los usuarios, y administra las cuentas. |
| **Usuario** | Dueño de vehículos. Ve y gestiona **solo sus datos**: sus automóviles, los servicios y mantenimientos de esos automóviles, sus teléfonos y su perfil. Ve en modo lectura los datos compartidos: catálogos, geografía, monedas, talleres, reparadores y sus teléfonos. |

Una cuenta de rol Usuario está vinculada a una persona (entidad `Usuario`). Esa persona define qué es "suyo". Una cuenta de rol Usuario **sin vínculo** puede iniciar sesión, pero no ve ni puede crear datos propios. Ver [07 - Cuentas](07-cuentas.md).

## Clasificación de las entidades

| Tipo | Entidades | Quién escribe |
| --- | --- | --- |
| **Propias del usuario** | Automoviles, ServiciosReparadores, Mantenimientos, Telefonos (de usuarios), Usuarios (el propio) | Administrador y el Usuario dueño |
| **Compartidas** | Todas las demás: catálogos, marcas, modelos, repuestos, geografía, monedas, talleres, reparadores | Solo Administrador (salvo los catálogos calculados, de solo lectura) |

La clasificación la confirmó el usuario al planificar los roles. Ver [decisiones](decisiones.md).

## Matriz de operaciones

La **lectura** está permitida a cualquier cuenta con sesión. Qué registros ve cada una lo decide la [propiedad](#propiedad-qué-datos-ve-cada-cuenta). Para las escrituras:

| Entity set | Alta (`POST /Set`) | Alta desde el padre | Modificación (PUT, PATCH, `$ref`) | Baja (DELETE) |
| --- | --- | --- | --- | --- |
| Automoviles | Administrador, Usuario (*) | — | Administrador, Usuario | Administrador, Usuario |
| ServiciosReparadores | Administrador | `Automoviles(k)/ServiciosReparadores`: Administrador, Usuario | Administrador, Usuario | Administrador, Usuario |
| Mantenimientos | Administrador | `ServiciosReparadores(k)/Mantenimientos`: Administrador, Usuario | Administrador, Usuario | Administrador, Usuario |
| Telefonos | Administrador | `Usuarios(k)/Telefonos`: Administrador, Usuario | Administrador, Usuario | Administrador, Usuario |
| Usuarios | Administrador | — | Administrador, Usuario | Administrador |
| EquipamientosAirbags, UbicacionesPieza | — | — | — | — |
| Todas las demás | Administrador | — | Administrador | Administrador |

(*) Cuando un Usuario crea un automóvil, **la API lo asigna como dueño** automáticamente. Si la cuenta no tiene persona vinculada, el alta se rechaza: 400 "La cuenta no está vinculada a un Usuario: pedile a un administrador que la vincule."

- Si el rol no puede hacer la operación: **403**.
- `EquipamientosAirbags` y `UbicacionesPieza` son **de solo lectura** para todos: son catálogos calculados y la base trae todas las combinaciones. Se asignan a los modelos y las piezas, que sí se modifican. En el contrato, sus escrituras declaran `x-simaveh-roles: []`.
- Las operaciones `$ref` cuentan como **modificación de la entidad que contiene la relación**, igual que los enlaces del cuerpo (`Navegacion@odata.bind`) cuentan como parte del alta o la edición. Por ejemplo, asignar la entidad reparadora de un servicio (`PUT /ServiciosReparadores(k)/EntidadReparadora/$ref`) es modificar el servicio.
- Cualquier combinación que no figure en la tabla queda solo para el Administrador.
- La matriz se publica en el contrato (`x-simaveh-roles`, ver [04](04-api-odata.md#contrato-openapi)).

### Por qué "alta desde el padre"

Los servicios, mantenimientos y teléfonos no tienen dueño propio: lo heredan del automóvil, del servicio o del usuario. Un alta suelta seguida de un `$ref` dejaría, entre los dos pedidos, un registro sin dueño que su creador no podría ver. Por eso el rol Usuario los crea **a través del padre**, en un solo pedido: el registro nace vinculado. Si el padre es ajeno, responde 404. Decisión del 2026-12-04; ver [decisiones](decisiones.md).

## Propiedad: qué datos ve cada cuenta

Para el rol Usuario, los datos se filtran por dueño **en todas las formas de acceso**: listas, obtener por clave, navegaciones, `$expand`, conteos y `$ref`. Lo ajeno se comporta como si **no existiera** (404 o ausente de las listas), no como prohibido: así no se revela que existe.

| Entidad | Ve | Escribe |
| --- | --- | --- |
| Automoviles | Los suyos (dueño = su Usuario) | Los suyos |
| ServiciosReparadores | Los de sus automóviles | Los suyos |
| Mantenimientos | Los de sus servicios | Los suyos |
| Telefonos | Los suyos y los de los reparadores | Solo los suyos (los de reparadores son de solo lectura) |
| Usuarios | Solo el propio | Solo el propio (sin borrarse) |
| Reparadores | Todos | — |
| Resto (compartidas) | Todo | — |

Consecuencias que vale la pena explicitar:

- En un taller (`EntidadesReparadoras(k)/ServiciosReparadores` o `$expand`), el Usuario ve **solo sus propios** servicios en ese taller.
- No puede asignar como dueño de su automóvil a otro Usuario, ni pasar un teléfono a otra persona. Los `$ref` y los enlaces del cuerpo hacia personas solo aceptan su propio Usuario, y un enlace a un dato ajeno (por ejemplo, el automóvil de otro en un servicio) responde 400 como si no existiera.
- No puede asignar el vehículo de otro a su servicio: el vehículo ajeno "no existe" (404).
- No puede tomar el teléfono de un reparador y agregarlo a su perfil.
- Cada pedido se evalúa con la cuenta del token: si un administrador cambia la persona vinculada, la sesión se corta y el próximo ingreso ya usa la nueva ([05](05-seguridad.md#vigencia-de-la-sesión-security-stamp)).

El Administrador no tiene filtro. Los procesos internos (migraciones, inicialización) tampoco.

## Interfaz

El front no decide permisos: los lee del contrato y adapta la interfaz (botones, menú, formularios). La API los aplica igual aunque un cliente intente saltearlos. Ver las specs del front (`simaveh-ui/specs/04-permisos-en-la-ui.md`).
