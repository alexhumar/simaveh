# Dominio - Mantenimiento

Servicios y mantenimientos de los vehículos, y los catálogos de lo que se mantiene: targets, recambios, periodicidades y ubicaciones.

## ServicioReparador

Una visita del vehículo a una entidad reparadora. **Entity set**: `ServiciosReparadores`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| FechaInicio | fecha y hora | Obligatoria, `<= FechaFin` |
| FechaFin | fecha y hora | Obligatoria, `>= FechaInicio` |
| KilometrajeVehiculo | decimal | `> 0`. Kilometraje del vehículo al momento del servicio. |
| MontoManoObra | decimal | **No se valida** (decisión explícita del código: "no se valida el monto del servicio reparador"). |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Vehiculo | N:1 | Automoviles | Asignar |
| EntidadReparadora | N:1 | EntidadesReparadoras | Asignar |
| MonedaMontoManoObra | N:1 | Monedas | Asignar |
| Mantenimientos | 1:N | Mantenimientos | Agregar (no se quitan desde el servicio) |

Reglas de negocio:

- Un servicio con fecha de fin anterior a la de inicio se rechaza (400).
- Propiedad: el servicio pertenece al dueño de su vehículo. Una cuenta de rol Usuario lo crea **desde su automóvil** (`POST /Automoviles(k)/ServiciosReparadores`), así nace vinculado. Ver [06 - Roles y propiedad](../06-roles-y-propiedad.md).
- Validaciones desactivadas: `EntidadReparadora`, `MonedaMontoManoObra` y `Vehiculo` obligatorios.
- **Sin definir**: si el kilometraje del servicio debe actualizar el kilometraje del vehículo o ser coherente con él. Hoy son independientes.

## Mantenimiento

Acción concreta hecha en un servicio. **Entity set**: `Mantenimientos`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Accion | [AccionMantenimiento](enumeraciones.md#accionmantenimiento) | Obligatoria, valor válido (Reparación o Reemplazo) |
| MontoRecambio | decimal | `>= 0` |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| ServicioReparador | N:1 | ServiciosReparadores | Asignar |
| Recambio | N:1 | Repuestos o KitsRepuestos (tipo abstracto) | Asignar |
| MonedaMontoRecambio | N:1 | Monedas | Asignar |
| Reparador | N:1 | Reparadores | Asignar |

- Propiedad: el mantenimiento pertenece al dueño del vehículo de su servicio. Una cuenta de rol Usuario lo crea **desde el servicio** (`POST /ServiciosReparadores(k)/Mantenimientos`).
- Validaciones desactivadas: `MonedaMontoRecambio`, `Recambio`, `Reparador` y `ServicioReparador` obligatorios.
- **Sin definir**: si el reparador debe trabajar en la entidad reparadora del servicio. Hoy no se controla.

## PeriodicidadMantenimiento

Cada cuánto hay que mantener un repuesto. **Entity set**: `PeriodicidadesMantenimiento`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Kilometros | entero | `> 0` |
| Dias | entero | `> 0` |
| Meses | entero | `> 0` |
| Anios | entero | `> 0` |
| EsDefault | booleano | Periodicidad por defecto, independiente del modelo de vehículo |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Repuesto | N:1 | Repuestos | Asignar |
| ModeloVehiculo | N:1 | ModelosVehiculo | Asignar |

- Hoy los cuatro plazos son obligatorios y mayores a cero.
- **Sin definir**:
  - Cómo se combinan los plazos ("lo que ocurra primero" es lo habitual).
  - Si alguno debería poder quedar vacío.
  - Si una periodicidad `EsDefault` debe quedar sin modelo.
- Validaciones desactivadas: `ModeloVehiculo` y target obligatorios.

## TargetMantenimiento

Tipo **abstracto** de lo que se mantiene. Tipos concretos: Pieza, Aceite y Fluido. Propiedades comunes:

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |
| Descripcion | texto | **Obligatorio** |

### Pieza

**Entity set**: `Piezas`. Clave: `Id` numérico generado (compartido con los demás targets).

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| UbicacionPieza | N:1 | UbicacionesPieza | Asignar |

Validación desactivada: `UbicacionPieza` obligatoria.

### Aceite

**Entity set**: `Aceites`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| ViscosidadSAEBajaTemperatura | entero | `>= 0` (el número antes de la W, ej. 10 en 10W-40) |
| ViscosidadSAEAltaTemperatura | entero | `>= 0` (ej. 40 en 10W-40) |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| RecomendacionesModeloVehiculo | N:M | ModelosVehiculo | Agregar, Quitar |

### Fluido

**Entity set**: `Fluidos`. Sin propiedades ni relaciones propias.

## UbicacionPieza

Ubicación de una pieza en el vehículo. **Entity set**: `UbicacionesPieza`. Sin relaciones propias.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Izquierda | booleano | Obligatorio. Verdadero: izquierda; falso: derecha. |
| Superior | booleano | Obligatorio. Verdadero: superior; falso: inferior. |

**Clave calculada** (`Id`, texto de 2 letras): `I`/`D` (izquierda/derecha) seguido de `S`/`I` (superior/inferior). Valores posibles, todos cargados en la base: `IS`, `II`, `DS`, `DI`.

## Recambio

Tipo **abstracto** de lo que se coloca en un vehículo. Tipos concretos: Repuesto y Kit. Relación común:

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Marca | N:1 | Marcas | Asignar |

Validación desactivada: `Marca` obligatoria.

### Repuesto

**Entity set**: `Repuestos`. Clave: `Id` numérico generado (compartido con Kit).

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| CodigoIdentificador | texto | **Obligatorio**. Código del fabricante. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| TargetMantenimiento | N:1 | Piezas, Aceites o Fluidos (tipo abstracto) | Asignar |
| PeriodicidadesMantenimiento | 1:N | PeriodicidadesMantenimiento | Agregar, Quitar |
| Kits | N:M | KitsRepuestos | Agregar, Quitar |
| RecomendacionesModeloVehiculo | N:M | ModelosVehiculo | Agregar, Quitar |

Validación desactivada: `TargetMantenimiento` obligatorio.

### Kit

Conjunto de repuestos que se vende junto. **Entity set**: `KitsRepuestos`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | Opcional |
| Descripcion | texto | Opcional |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Repuestos | N:M | Repuestos | Agregar, Quitar |

Validación desactivada: al menos un repuesto.
