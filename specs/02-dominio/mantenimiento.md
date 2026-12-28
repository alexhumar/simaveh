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
- **El servicio actualiza el kilometraje del vehículo, solo para arriba.** Al guardar un servicio (alta suelta o desde el automóvil, edición o cambio de vehículo por `$ref`), si su `KilometrajeVehiculo` es mayor que el `Kilometraje` del vehículo, el vehículo pasa a tener ese valor. Si es menor (por ejemplo, se carga un servicio viejo), el vehículo no cambia: el odómetro nunca baja. El vehículo se guarda en la misma operación que el servicio.
- No se valida la coherencia entre servicios: se acepta un servicio con fecha posterior a otro y menos kilómetros.
- Borrar un servicio no cambia el kilometraje del vehículo.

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
| Kilometros | entero, opcional | Si se carga, `> 0` |
| Dias | entero, opcional | Si se carga, `> 0` |
| Meses | entero, opcional | Si se carga, `> 0` |
| Anios | entero, opcional | Si se carga, `> 0` |
| EsDefault | booleano | Periodicidad por defecto: se usa cuando el repuesto no tiene una para el modelo del vehículo. **No lleva modelo**. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Repuesto | N:1 | Repuestos | Asignar |
| ModeloVehiculo | N:1 | ModelosVehiculo | Asignar |

- **Vence por kilómetros o por tiempo, lo que ocurra primero.** Los cuatro plazos son opcionales, pero tiene que haber al menos uno: kilómetros, o un plazo de tiempo (días, meses o años). Si falta, el alta o la edición responde 400 ("La periodicidad tiene que indicar kilometros o un plazo de tiempo...").
- El plazo de tiempo es la **suma** de años, meses y días, aplicada a la fecha desde la que se cuenta. Por ejemplo, 1 año y 6 meses desde el 15/01/2026 vence el 15/07/2027.
- **Cuál se aplica**: la periodicidad del repuesto para el modelo del vehículo; si no hay, la marcada `EsDefault`.
- **La de por defecto no lleva modelo**: asignarle un modelo, o marcar como `EsDefault` una que lo tiene, responde 400 ("Una periodicidad por defecto vale para todos los modelos: no puede tener modelo.").
- **No se repiten**: una periodicidad por repuesto y modelo, y una por defecto por repuesto. Repetirla responde 400 ("Ya existe una periodicidad de ese repuesto para ese modelo." o "Ya existe una periodicidad por defecto de ese repuesto."). Como las relaciones se asignan por `$ref`, se controla cuando están todas: al asignar la última, o al marcarla `EsDefault`. Si en una base quedaron repetidas de antes de esta regla, se usa la de menor Id.
- Ni el repuesto ni el modelo son obligatorios al validar, como el resto de las relaciones.

## Próximos mantenimientos

Aviso de qué repuestos de cada vehículo están vencidos o por vencer. Se calcula **en el momento de cada consulta** (`GET /mantenimientos-proximos`, ver [04 - API](../04-api-odata.md#próximos-mantenimientos)): no se guarda ni hay procesos en segundo plano. Lo muestra el panel de inicio del front.

**Qué repuestos se controlan** en cada vehículo:

- Los **recomendados** para su modelo (`ModeloVehiculo.RepuestosRecomendados`).
- Los que **ya se le reemplazaron** alguna vez: mantenimientos con acción `Reemplazo` en sus servicios. Un **kit** reemplazado cuenta como reemplazo de cada uno de sus repuestos.
- Un repuesto sin periodicidad aplicable (ver arriba) no se informa.

**Desde cuándo se cuenta**:

- Desde el **último reemplazo**: el servicio con la fecha de fin más reciente. Se usan su `FechaFin` y su `KilometrajeVehiculo`.
- Si **nunca se reemplazó**: desde 0 km y desde el 1 de enero del año de fabricación del vehículo. Se marca como *sin historial*.

**Kilometraje actual**: el mayor entre el `Kilometraje` del vehículo y el `KilometrajeVehiculo` de sus servicios. En general coinciden, porque cada servicio sube el del vehículo ([arriba](#servicioreparador)); difieren si el kilometraje del vehículo se corrigió a mano por debajo del de algún servicio.

**Estado** de cada repuesto:

| Estado | Cuándo |
| --- | --- |
| Vencido | Se alcanzó el kilometraje de vencimiento o la fecha de vencimiento (el mismo día ya está vencido) |
| Próximo | No está vencido, pero faltan a lo sumo **1.000 km** o **30 días** |
| Al día | Falta más que eso |

Los umbrales de "Próximo" se configuran ([08](../08-persistencia-y-operacion.md#configuración)). La fecha de hoy es la local del servidor, igual que las fechas de los servicios.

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

Ubicación de una pieza en el vehículo. **Entity set**: `UbicacionesPieza`. Sin relaciones propias. **Solo lectura**: nadie la crea, modifica ni borra (403), porque la base trae todas las combinaciones; se asigna a las piezas.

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
