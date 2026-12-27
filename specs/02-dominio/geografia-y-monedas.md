# Dominio - Geografía y monedas

## Jerarquía geográfica

`Pais` → `Provincia` → `Partido` → `Localidad`. La base trae las de **Argentina** (23 provincias, con sus partidos o departamentos y sus localidades, y la Ciudad Autónoma de Buenos Aires, con sus comunas y barrios) y las de **Uruguay** (19 departamentos, cada uno con un único partido de su mismo nombre y sus localidades; en Montevideo, sus barrios). Ver [datos iniciales](../03-datos-iniciales.md).

Todas son compartidas: cualquier cuenta las ve y solo el Administrador las gestiona.

### Pais

**Entity set**: `Paises`. Clave: `Id` numérico.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Provincias | 1:N | Provincias | Agregar (no se quitan desde el país) |

### Provincia

Primera división del país (provincia en Argentina, departamento en Uruguay). **Entity set**: `Provincias`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Pais | N:1 | Paises | Asignar |
| Partidos | 1:N | Partidos | Agregar (no se quitan desde la provincia) |

### Partido

Segunda división (partido, departamento o comuna). Uruguay no tiene una división equivalente: se usa un partido por departamento, con su mismo nombre. **Entity set**: `Partidos`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Provincia | N:1 | Provincias | Asignar |
| Localidades | 1:N | Localidades | Agregar (no se quitan desde el partido) |

Validación desactivada: `Provincia` obligatoria.

### Localidad

**Entity set**: `Localidades`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |
| CPA | texto | Opcional. Código postal: CPA argentino (`B1876ABC`) o código de 4 o 5 dígitos (Argentina antes del CPA, Uruguay). Se guarda en mayúsculas. Las localidades de los datos iniciales no lo tienen. Hasta la 0.17.0 era obligatorio en las altas y ediciones. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Partido | N:1 | Partidos | Asignar |

Validación desactivada: `Partido` obligatorio.

Reglas comunes: las relaciones son consistentes en ambos lados. Cambiar la provincia de un partido lo quita de la provincia anterior y lo agrega a la nueva, y lo mismo pasa en cada nivel.

## Moneda

**Entity set**: `Monedas`. **Clave de texto**: el código **ISO 4217** alfabético (`ARS`, `USD`, `EUR`), que se carga en el alta y no se puede cambiar. En la URL va entre comillas: `/simaveh/Monedas('ARS')`.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Id | texto | **Obligatorio**. Código ISO 4217: tres letras, guardadas en mayúsculas (`usd` se guarda `USD`). |
| Nombre | texto | **Obligatorio** |

La base trae las ~180 monedas de la norma ISO 4217, con su nombre en español (ver [datos iniciales](../03-datos-iniciales.md)). Se usan en los montos de servicios y mantenimientos y en los tipos de cambio.

## TipoCambio

Cotización entre dos monedas en una fecha. **Entity set**: `TiposCambio`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| CoeficienteCambio | decimal | `> 0`. Cuántas unidades de la moneda de destino vale **una** de la de origen: con origen USD y destino ARS, 1 USD = coeficiente ARS. |
| Fecha | fecha y hora | Obligatoria |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| MonedaOrigen | N:1 | Monedas | Asignar |
| MonedaDestino | N:1 | Monedas | Asignar |

- **Las monedas tienen que ser distintas**: asignar como destino la misma moneda que el origen, o al revés, responde 400 ("La moneda de destino tiene que ser distinta de la de origen."). Se controla al asignar la segunda por `$ref`; con una sola todavía no hay nada que comparar.
- Las monedas no son obligatorias al validar, como el resto de las relaciones (se asignan después del alta).
- **Sin definir**: si los montos se deben convertir automáticamente en algún reporte. Hoy no hay conversión.
