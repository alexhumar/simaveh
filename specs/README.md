# Especificaciones de SiMaVeh (API)

Especificación funcional de **SiMaVeh**, el sistema de administración y registro de mantenimientos vehiculares: qué hace, qué reglas cumple y qué se decidió en cada caso. Es la referencia para consultar el comportamiento sin leer el código.

- Estas specs cubren el **dominio y el servidor** (entidades, reglas, datos iniciales, endpoints, seguridad).
- La interfaz web tiene sus propias specs en el repositorio del front (`simaveh-ui/specs/`). Remiten a estas para todo lo que es dominio o API.
- El **cómo** está implementado (clases, patrones, comandos) está en [AGENTS.md](../AGENTS.md). Las specs citan clases solo cuando ayuda a ubicar una regla.

Versión vigente de la API: **0.10.1** (ver [historial](09-versionado.md)).

## Índice

| Documento | Contenido |
| --- | --- |
| [01 - Visión general](01-vision-general.md) | Propósito, actores, glosario y arquitectura |
| [02 - Dominio](02-dominio/README.md) | Entidades, propiedades, relaciones y validaciones, por área |
| ↳ [Vehículos](02-dominio/vehiculos.md) | Vehículo/Automóvil, Marca, Modelo, Grupo, Airbags, Fuentes de energía, Neumáticos, Presiones |
| ↳ [Mantenimiento](02-dominio/mantenimiento.md) | Servicio reparador, Mantenimiento, Periodicidad, Targets, Recambios, Ubicación de pieza |
| ↳ [Personas y reparadores](02-dominio/personas-y-reparadores.md) | Persona (Usuario, Reparador), Teléfono, Entidad reparadora, Dirección, catálogos |
| ↳ [Geografía y monedas](02-dominio/geografia-y-monedas.md) | País, Provincia, Partido, Localidad, Moneda, Tipo de cambio |
| ↳ [Enumeraciones](02-dominio/enumeraciones.md) | Valores de los enums y sus códigos |
| [03 - Datos iniciales](03-datos-iniciales.md) | Qué datos trae la base al crearse |
| [04 - API OData](04-api-odata.md) | Rutas, operaciones, consultas, relaciones, errores y contrato OpenAPI |
| [05 - Seguridad](05-seguridad.md) | Login, tokens, vigencia de la sesión, contraseñas |
| [06 - Roles y propiedad](06-roles-y-propiedad.md) | Qué puede hacer cada rol y qué datos ve cada cuenta |
| [07 - Cuentas](07-cuentas.md) | Administración de cuentas y vínculo con la persona |
| [08 - Persistencia y operación](08-persistencia-y-operacion.md) | Base de datos, migraciones, arranque, configuración, logs |
| [09 - Versionado](09-versionado.md) | Política de versiones e historial |
| [Decisiones](decisiones.md) | Registro de decisiones tomadas, con fecha y motivo |
| [Pendientes](pendientes.md) | Lo no definido, lo no probado y los defectos conocidos |

## Convenciones

- **Obligatorio** en las tablas de entidades significa que la API rechaza el alta o la modificación sin ese dato (400). Lo que no se marca es opcional.
- Las reglas que existen en el código pero están **desactivadas** (comentadas) se listan aparte, con el motivo, para que no se confundan con reglas vigentes.
- Lo que todavía no está definido se marca como **Sin definir** y se agrega a [pendientes](pendientes.md); no se completa con suposiciones.
- Los nombres de entidades y propiedades son los de la API (`ServicioReparador`, `MontoManoObra`). El nombre del **entity set** (plural, el de la URL) se indica en cada entidad.

## Mantenimiento de estas specs

Cada cambio de comportamiento, regla, endpoint o decisión actualiza la spec correspondiente **en el mismo cambio** (ver la sección "Specs" de [AGENTS.md](../AGENTS.md)). Las decisiones nuevas se registran en [decisiones.md](decisiones.md) con su fecha.
