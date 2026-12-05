# Dominio - Enumeraciones

Los enums viajan en la API por su **nombre** (`"Reemplazo"`, `"Radial"`). Cada uno tiene además un código corto, que se usa en claves calculadas y en las representaciones textuales.

## AccionMantenimiento

Usado en `Mantenimiento.Accion`.

| Valor | Texto | Significado |
| --- | --- | --- |
| Reparacion | Reparación | Se reparó el recambio existente |
| Reemplazo | Reemplazo | Se colocó un recambio nuevo |

## TipoAirbagLateral

Usado en los cuatro laterales de `EquipamientoAirbags`. El código forma parte de la [clave calculada](vehiculos.md#equipamientoairbags).

| Valor | Código | Significado |
| --- | --- | --- |
| NoPosee | N | Sin airbag en esa posición |
| Lateral | L | Airbag lateral |
| Cortina | C | Airbag de cortina |
| Ambos | A | Lateral y de cortina |

## ConstruccionCarcasaNeumatico

Usado en `Neumatico.ConstruccionCarcasa`. El código es la letra de la nomenclatura del neumático (`205/55R16`).

| Valor | Código | Significado |
| --- | --- | --- |
| CintasOpuestas | B | Cintas opuestas |
| Diagonal | D | Diagonal |
| Radial | R | Radial |

## TipoVehiculoNeumatico

Usado en `Neumatico.Tipo`. El código es el prefijo de la nomenclatura (`P205/55R16`).

| Valor | Código | Significado |
| --- | --- | --- |
| Pasajero | P | Vehículos de pasajeros |
| CamionLigero | LT | Camión ligero (light truck) |
| TrailerEspecial | ST | Tráiler especial (special trailer) |
| UsoTemporal | T | Uso temporal (auxilio) |
