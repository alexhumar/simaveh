# 02 - Dominio

Entidades del sistema, agrupadas por área. Cada entidad documenta:

- **Entity set**: nombre de la colección en la API (`/simaveh/<EntitySet>`).
- **Clave**: tipo y cómo se asigna.
- **Propiedades**: tipo y reglas de validación vigentes.
- **Relaciones**: cardinalidad, entidad destino y cómo se asignan por la API.
- **Validaciones desactivadas**: reglas que existen en el código pero están comentadas, y por qué.

## Reglas comunes a todas las entidades

- **Clave**: casi todas usan un `Id` numérico (`long`) que genera la base al crear. Excepciones:
  - `Moneda`: el Id es el **código ISO 4217** alfabético (`ARS`, `USD`), y se carga en el alta.
  - `EquipamientoAirbags` y `UbicacionPieza`: el Id es un **código calculado** a partir de sus propiedades (ver cada entidad). No se carga ni se genera en la base. Son de **solo lectura**: la base trae todas las combinaciones.
- **Textos**: la API **recorta** los textos que recibe (espacios al principio y al final), antes de validar y guardar. "Obligatorio" para un texto significa no nulo y distinto de vacío (`""`), así que un texto con solo espacios se rechaza. La patente, el código postal y el código de moneda se guardan además **en mayúsculas**.
- **Datos que no se repiten** (sin distinguir mayúsculas): los nombres de marcas, países, monedas, categorías de marca y tipos (de documento, de teléfono, de entidad reparadora y de fuente de energía); el nombre de una provincia dentro de su país, de un partido dentro de su provincia, de una localidad dentro de su partido y de un grupo de modelo dentro de su marca; el documento (tipo y número) entre los usuarios y entre los reparadores; la patente y el número de chasis. Repetirlos responde 400 ("Ya existe una marca con el nombre 'Peugeot'."), también al cambiar el padre por `$ref`. Ver [04 - API OData](../04-api-odata.md#errores).
- **Números**: las reglas `> 0` o `>= 0` se indican en cada propiedad. Los decimales se guardan como `decimal(65,30)`.
- **Fechas**: `DateTime`. La API las recibe y devuelve en ISO 8601 con zona horaria (`DateTimeOffset` de OData).
- **Reglas que dependen de una relación** (el DNI según el tipo de documento, las monedas distintas de un tipo de cambio, la periodicidad por defecto sin modelo): se controlan en el alta y la edición cuando la relación viene en el cuerpo (como enlace, [04](../04-api-odata.md#relaciones)), y también al asignarla por `$ref`, que valida la entidad resultante. Si no es válida, 400 y no se guarda nada.
- **Relaciones obligatorias**: ninguna relación se exige al validar. Hasta la 0.19.0 las relaciones solo se asignaban después del alta (con `$ref`), así que un validador que las exigiera hacía imposible crear la entidad: por eso esas reglas están comentadas en el código. La decisión original (2019) quedó documentada así: *"se dejan comentadas las referencias a objetos hasta poder ingresarlos en un único request"*. Desde la 0.20.0 se pueden asignar en el mismo pedido del alta, pero **sin definir** cuáles serían obligatorias ([pendientes](../pendientes.md)). Ver [decisiones](../decisiones.md).
- **Mensajes de validación**: los de FluentValidation, en su idioma por defecto. Ver [errores](../04-api-odata.md#errores).

## Columna "Asignación" en las tablas de relaciones

Indica qué operaciones `$ref` expone la API para esa relación. Las que se pueden **Asignar** también van en el cuerpo del alta y la edición, como enlace (`Navegacion@odata.bind`, [04](../04-api-odata.md#relaciones)):

| Valor | Significado |
| --- | --- |
| **Asignar** | `PUT /Set(k)/Navegacion/$ref`. Reemplaza la relación simple. No se vacía, por diseño ([decisiones](../decisiones.md)). |
| **Agregar** | `POST /Set(k)/Navegacion/$ref`. Agrega un elemento a la colección. |
| **Quitar** | `DELETE /Set(k)/Navegacion(kRel)/$ref`. Quita un elemento de la colección. |
| **Solo lectura** | Se consulta (`GET /Set(k)/Navegacion` o `$expand`) pero no se modifica desde este lado. |

## Jerarquías (herencia)

Cada tipo abstracto tiene su tabla y cada tipo concreto la suya (herencia **TPT**, tabla por tipo). Los tipos abstractos no tienen entity set: se consultan por sus tipos concretos.

| Tipo abstracto | Tipos concretos (entity set) |
| --- | --- |
| `Vehiculo` | `Automovil` (Automoviles) |
| `Persona` | `Usuario` (Usuarios), `Reparador` (Reparadores) |
| `Recambio` | `Repuesto` (Repuestos), `Kit` (KitsRepuestos) |
| `TargetMantenimiento` | `Pieza` (Piezas), `Aceite` (Aceites), `Fluido` (Fluidos) |

Una relación que apunta a un tipo abstracto (por ejemplo `Telefono.Persona`) acepta cualquiera de sus tipos concretos. En las respuestas, la entidad relacionada trae `@odata.type` con su tipo concreto.

## Índice de entidades (33 entity sets)

| Entity set | Entidad | Área |
| --- | --- | --- |
| Aceites | Aceite | [Mantenimiento](mantenimiento.md#aceite) |
| Automoviles | Automovil | [Vehículos](vehiculos.md#vehiculo-y-automovil) |
| CategoriasMarca | CategoriaMarca | [Vehículos](vehiculos.md#categoriamarca) |
| Direcciones | Direccion | [Personas y reparadores](personas-y-reparadores.md#direccion) |
| EntidadesReparadoras | EntidadReparadora | [Personas y reparadores](personas-y-reparadores.md#entidadreparadora) |
| EquipamientosAirbags | EquipamientoAirbags | [Vehículos](vehiculos.md#equipamientoairbags) |
| Fluidos | Fluido | [Mantenimiento](mantenimiento.md#fluido) |
| FuentesEnergia | FuenteEnergia | [Vehículos](vehiculos.md#fuenteenergia) |
| GruposModelo | GrupoModelo | [Vehículos](vehiculos.md#grupomodelo) |
| KitsRepuestos | Kit | [Mantenimiento](mantenimiento.md#kit) |
| Localidades | Localidad | [Geografía y monedas](geografia-y-monedas.md#localidad) |
| Mantenimientos | Mantenimiento | [Mantenimiento](mantenimiento.md#mantenimiento) |
| Marcas | Marca | [Vehículos](vehiculos.md#marca) |
| ModelosVehiculo | ModeloVehiculo | [Vehículos](vehiculos.md#modelovehiculo) |
| Monedas | Moneda | [Geografía y monedas](geografia-y-monedas.md#moneda) |
| Neumaticos | Neumatico | [Vehículos](vehiculos.md#neumatico) |
| Paises | Pais | [Geografía y monedas](geografia-y-monedas.md#pais) |
| Partidos | Partido | [Geografía y monedas](geografia-y-monedas.md#partido) |
| PeriodicidadesMantenimiento | PeriodicidadMantenimiento | [Mantenimiento](mantenimiento.md#periodicidadmantenimiento) |
| Piezas | Pieza | [Mantenimiento](mantenimiento.md#pieza) |
| PresionesNeumatico | PresionNeumatico | [Vehículos](vehiculos.md#presionneumatico) |
| Provincias | Provincia | [Geografía y monedas](geografia-y-monedas.md#provincia) |
| Reparadores | Reparador | [Personas y reparadores](personas-y-reparadores.md#reparador) |
| Repuestos | Repuesto | [Mantenimiento](mantenimiento.md#repuesto) |
| ServiciosReparadores | ServicioReparador | [Mantenimiento](mantenimiento.md#servicioreparador) |
| Telefonos | Telefono | [Personas y reparadores](personas-y-reparadores.md#telefono) |
| TiposCambio | TipoCambio | [Geografía y monedas](geografia-y-monedas.md#tipocambio) |
| TiposDocumento | TipoDocumento | [Personas y reparadores](personas-y-reparadores.md#catálogos-de-tipos) |
| TiposEntidadReparadora | TipoEntidadReparadora | [Personas y reparadores](personas-y-reparadores.md#catálogos-de-tipos) |
| TiposFuenteEnergia | TipoFuenteEnergia | [Vehículos](vehiculos.md#tipofuenteenergia) |
| TiposTelefono | TipoTelefono | [Personas y reparadores](personas-y-reparadores.md#catálogos-de-tipos) |
| UbicacionesPieza | UbicacionPieza | [Mantenimiento](mantenimiento.md#ubicacionpieza) |
| Usuarios | Usuario | [Personas y reparadores](personas-y-reparadores.md#usuario) |

## Mapa de relaciones principales

```
Usuario ─1:N─ Vehiculo(Automovil) ─1:N─ ServicioReparador ─1:N─ Mantenimiento
                 │                          │                     ├─ Recambio (Repuesto | Kit)
                 └─ ModeloVehiculo           ├─ EntidadReparadora   ├─ Reparador
                      ├─ GrupoModelo ─ Marca  └─ Moneda             └─ Moneda
                      ├─ EquipamientoAirbags
                      ├─ TipoFuenteEnergia
                      └─ recomendaciones: Aceites, FuentesEnergia, Repuestos, PresionesNeumatico

Persona (Usuario | Reparador) ─1:N─ Telefono ─ TipoTelefono
Reparador ─N:M─ EntidadReparadora ─ Direccion ─ Localidad ─ Partido ─ Provincia ─ Pais
Repuesto ─ TargetMantenimiento (Pieza | Aceite | Fluido); Kit ─N:M─ Repuesto
```
