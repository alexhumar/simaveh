# Dominio - Vehículos

Vehículos y su catálogo técnico: marcas, modelos, equipamiento de airbags, fuentes de energía, neumáticos y presiones.

## Vehiculo y Automovil

`Vehiculo` es abstracto; `Automovil` es el único tipo concreto. **Entity set**: `Automoviles`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Kilometraje | decimal | `>= 0`. Lo sube cada servicio reparador con más kilómetros ([02 - Mantenimiento](mantenimiento.md#servicioreparador)). Se puede editar a mano, incluso a un valor menor que el de sus servicios, para corregir errores de carga. |
| AnioFabricacion | entero | `> 1890` |
| Patente | texto | **Obligatorio**, en mayúsculas y sin espacios: formato argentino viejo (`AAA123`), Mercosur (`AA123BB`) o uruguayo (`ABC1234`). No se repite entre todos los automóviles, aunque sean de otro usuario. |
| NumeroChasis | texto | **Obligatorio**. No se repite entre todos los automóviles (sin distinguir mayúsculas). |
| CodigoColorPintura | texto | Opcional |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| ModeloVehiculo | N:1 | ModelosVehiculo | Asignar |
| Usuario (dueño) | N:1 | Usuarios | Asignar. Para el rol Usuario lo asigna la API sola al crear (ver [roles](../06-roles-y-propiedad.md)). |
| ServiciosReparadores | 1:N | ServiciosReparadores | Agregar (no se pueden quitar desde el vehículo) |

Reglas de negocio:

- Un vehículo tiene **un solo dueño**. Cambiar el dueño lo quita de los vehículos del dueño anterior.
- Cambiar el modelo a "ninguno" no tiene efecto: una vez asignado, el modelo solo se reemplaza por otro.
- Validaciones desactivadas: `ModeloVehiculo` y `Usuario` obligatorios. Se comentaron el 2026-12-04 porque hacían imposible crear un automóvil: las relaciones se asignan después del alta. El dueño igual queda garantizado para el rol Usuario, porque la API lo asigna sola. Ver [decisiones](../decisiones.md).
- Propiedad: el vehículo **pertenece** a su Usuario. Ver [06 - Roles y propiedad](../06-roles-y-propiedad.md).

## Marca

**Entity set**: `Marcas`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Categorias | N:M | CategoriasMarca | Agregar, Quitar |

Una marca puede fabricar cosas de varias categorías: automóviles, neumáticos, lubricantes, fluidos, repuestos y fuentes de energía. La base trae ~570 marcas cargadas ([datos iniciales](../03-datos-iniciales.md)).

## CategoriaMarca

**Entity set**: `CategoriasMarca`. Clave: `Id` numérico.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Marcas | N:M | Marcas | Agregar, Quitar |

Valores iniciales: Automóvil, Fluido, Fuente de Energía, Lubricante, Neumático, Repuesto.

## GrupoModelo

Familia de modelos de una marca (ej. "206" de Peugeot). **Entity set**: `GruposModelo`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Marca | N:1 | Marcas | Asignar |

Validación desactivada: `Marca` obligatoria.

## ModeloVehiculo

Versión concreta de un grupo de modelo (ej. "206 XT"). **Entity set**: `ModelosVehiculo`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Version | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| GrupoModelo | N:1 | GruposModelo | Asignar |
| Airbags | N:1 | EquipamientosAirbags | Asignar |
| TipoFuenteEnergia | N:1 | TiposFuenteEnergia | Asignar |
| AceitesRecomendados | N:M | Aceites | Agregar, Quitar |
| FuentesEnergiaRecomendadas | N:M | FuentesEnergia | Agregar, Quitar |
| RepuestosRecomendados | N:M | Repuestos | Agregar, Quitar |
| PresionesNeumaticoRecomendadas | N:M | PresionesNeumatico | Agregar, Quitar |

Las cuatro colecciones de recomendaciones son bidireccionales: cada aceite, fuente de energía, repuesto o presión conoce los modelos que lo recomiendan (`RecomendacionesModeloVehiculo`).

Validaciones desactivadas: `GrupoModelo` y `TipoFuenteEnergia` obligatorios.

## EquipamientoAirbags

Combinación de airbags que puede tener un modelo. **Entity set**: `EquipamientosAirbags`. Sin relaciones propias. **Solo lectura**: nadie lo crea, modifica ni borra (403); se asigna a los modelos.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Conductor | booleano | Obligatorio |
| Acompanante | booleano | Obligatorio |
| DelanteroIzquierdo | [TipoAirbagLateral](enumeraciones.md#tipoairbaglateral) | Obligatorio, valor válido del enum |
| DelanteroDerecho | TipoAirbagLateral | Ídem |
| TraseroIzquierdo | TipoAirbagLateral | Ídem |
| TraseroDerecho | TipoAirbagLateral | Ídem |

**Clave calculada** (`Id`, texto): se arma con las propiedades, en este orden:

1. `C` si tiene airbag de conductor, `NC` si no.
2. `A` si tiene de acompañante, `NA` si no.
3. El código de cada lateral, en orden delantero izquierdo, delantero derecho, trasero izquierdo y trasero derecho: `N` (no posee), `L` (lateral), `C` (cortina), `A` (ambos).

Ejemplo: conductor y acompañante, laterales delanteros y ningún trasero → `CALLNN`.

- La base trae **todas las combinaciones posibles**: 2 × 2 × 4⁴ = 1024 ([datos iniciales](../03-datos-iniciales.md)).
- Como el Id depende de los valores, modificar un equipamiento equivaldría a convertirlo en otra combinación, y la base ya las tiene todas: por eso es de solo lectura ([decisiones](../decisiones.md)).

## TipoFuenteEnergia

**Entity set**: `TiposFuenteEnergia`. Clave: `Id` numérico.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |
| Descripcion | texto | Hasta 100 caracteres |

Valores iniciales: Bio, Carbón, Petróleo, Gas Natural, Alcohol, Electricidad.

## FuenteEnergia

Combustible o tipo de carga comercial (ej. "Nafta Super", "GNC", "Carga eléctrica rápida"). **Entity set**: `FuentesEnergia`. Clave: `Id` numérico.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Marca | N:1 | Marcas | Asignar |
| TipoFuenteEnergia | N:1 | TiposFuenteEnergia | Asignar |
| RecomendacionesModeloVehiculo | N:M | ModelosVehiculo | Agregar, Quitar |

Validaciones desactivadas: `Marca` y `TipoFuenteEnergia` obligatorias. La base trae 22 fuentes de energía, cada una con su marca y tipo.

## Neumatico

**Entity set**: `Neumaticos`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Modelo | texto | **Obligatorio** |
| Tipo | [TipoVehiculoNeumatico](enumeraciones.md#tipovehiculoneumatico) | Obligatorio, valor válido |
| ConstruccionCarcasa | [ConstruccionCarcasaNeumatico](enumeraciones.md#construccioncarcasaneumatico) | Obligatorio, valor válido |
| AnchuraSeccionalNominal | entero | `> 0` (ancho en mm) |
| RelacionAnchoAlto | entero, opcional | Relación de aspecto: alto del perfil como % del ancho. Si falta, se asume 82. Si supera 200, es el diámetro total del neumático en mm. |
| DiametroLLanta | entero | `> 0` (pulgadas de la llanta) |
| IndiceCarga | entero | `> 0` |
| IndiceVelocidad | texto | **Obligatorio** (ej. `H`, `V`) |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Marca | N:1 | Marcas | Asignar |

La representación textual sigue la nomenclatura del neumático: marca y modelo, código de tipo, ancho, `/`, relación de aspecto, código de construcción, diámetro, un espacio, índice de carga e índice de velocidad. Por ejemplo, `P205/55R16 91V`. Validación desactivada: `Marca` obligatoria.

## PresionNeumatico

Presión recomendada de inflado. **Entity set**: `PresionesNeumatico`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| RuedasDelanteras | decimal (PSI) | `> 0` |
| RuedasTraseras | decimal (PSI) | `> 0` |
| VehiculoCargado | booleano | Indica si la presión es para el vehículo cargado |
| EsUniversal | booleano, calculado | Verdadero si no está asociada a un neumático en particular. Es interno del dominio: no se guarda ni se expone en la API. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Neumatico | N:1 | Neumaticos | Asignar |
| RecomendacionesModeloVehiculo | N:M | ModelosVehiculo | Agregar, Quitar |

Validaciones desactivadas: `Neumatico` y modelo obligatorios.
