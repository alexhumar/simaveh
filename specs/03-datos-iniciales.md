# 03 - Datos iniciales

Al crear la base (primera ejecución de la API), las migraciones cargan los **catálogos** necesarios para empezar a usar el sistema. Estos datos tienen Ids fijos y forman parte de las migraciones del dominio: cambiarlos requiere una migración nueva.

## Catálogos cargados

| Entidad | Cantidad aprox. | Contenido |
| --- | --- | --- |
| Paises | 2 | Argentina y Uruguay |
| Provincias | 42 | Las 23 provincias argentinas y los 19 departamentos de Uruguay |
| Partidos | ~510 | Partidos y departamentos de las provincias **argentinas** (Uruguay no tiene segundo nivel cargado) |
| Localidades | ~4.280 | Localidades argentinas, con su código postal |
| Monedas | 179 | Todas las monedas de la norma ISO 4217, con el código como Id y el nombre en español |
| Marcas | ~570 | Marcas de automóviles, neumáticos, lubricantes, fluidos, repuestos y combustibles, con sus categorías |
| CategoriasMarca | 6 | Automóvil, Fluido, Fuente de Energía, Lubricante, Neumático, Repuesto |
| TiposFuenteEnergia | 6 | Bio, Carbón, Petróleo, Gas Natural, Alcohol, Electricidad |
| FuentesEnergia | 22 | Combustibles y cargas comerciales (Nafta Super, Infinia, V-Power, GNC, Biodiesel, carga eléctrica convencional / semi-rápida / rápida, ...), con su marca y tipo |
| EquipamientosAirbags | 1.024 | Todas las combinaciones posibles de airbags |
| UbicacionesPieza | 4 | Izquierda/derecha × superior/inferior |
| TiposDocumento | 5 | DNI, Libreta de enrolamiento, Libreta cívica, Pasaporte, Documento de viaje Mercosur |
| TiposEntidadReparadora | 5 | Mecánico particular, Taller mecánico, Estación de servicio, Lubricentro, Hogar |
| TiposTelefono | 6 | Casa, Móvil, Trabajo, Fax laboral, Fax personal, Localizador |

El detalle de los nombres y descripciones de los catálogos de tipos está en [Personas y reparadores](02-dominio/personas-y-reparadores.md#catálogos-de-tipos).

## Correcciones de datos

| Fecha | Migración | Corrección |
| --- | --- | --- |
| 2026-11-21 | `CorreccionDatosSeedMonedaYTipoDocumento` (eliminada) | Código de la moneda venezolana (VES) y descripción del DNI |

Desde la 0.11.0 las migraciones se reiniciaron: las correcciones ya vienen incluidas en la migración inicial (`InicialPostgreSql`).

## Lo que no se carga

- **No** se cargan vehículos, personas, talleres, repuestos, modelos ni servicios: son datos de uso.
- La carpeta `Documentation/Scripts` tiene un script SQL opcional para PostgreSQL (`SMV - Script Post DataSeed.sql`) con **datos de ejemplo**: un grupo y modelos de vehículo, targets, repuestos y un kit, direcciones, talleres, personas, un automóvil y sus relaciones. No se ejecuta solo: se corre con `psql` (el comando está en el script) o desde un cliente SQL. Los Ids que usa suponen una base recién creada, y al final lleva las secuencias de Id al mayor cargado, para que las altas por la API no choquen.

## Cuenta inicial

La primera vez que arranca, si no hay ningún administrador, la API crea la cuenta **`admin` / `admin`**. No es un dato del dominio: vive en las tablas de identidad. Ver [05 - Seguridad](05-seguridad.md#cuenta-inicial).
