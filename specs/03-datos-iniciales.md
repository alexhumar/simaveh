# 03 - Datos iniciales

Al crear la base (primera ejecución de la API), las migraciones cargan los **catálogos** necesarios para empezar a usar el sistema. Alcanzan para que una cuenta de rol Usuario cargue su automóvil, registre un service y reciba avisos de [próximos mantenimientos](02-dominio/mantenimiento.md#próximos-mantenimientos) sin que el Administrador prepare nada. Estos datos tienen Ids fijos y forman parte de las migraciones del dominio: cambiarlos requiere una migración nueva.

## Catálogos cargados

| Entidad | Cantidad aprox. | Contenido |
| --- | --- | --- |
| Paises | 2 | Argentina y Uruguay |
| Provincias | 43 | Las 23 provincias argentinas, la Ciudad Autónoma de Buenos Aires y los 19 departamentos de Uruguay |
| Partidos | 548 | Partidos y departamentos de las provincias argentinas, las 15 comunas de CABA y uno por departamento de Uruguay, con su mismo nombre |
| Localidades | 4.686 | Localidades argentinas, los 48 barrios de CABA y 364 localidades de Uruguay (en Montevideo, sus barrios). Sin código postal (es opcional) |
| Monedas | 179 | Todas las monedas de la norma ISO 4217, con el código como Id y el nombre en español |
| Marcas | 582 | Marcas de automóviles, neumáticos, lubricantes, fluidos, repuestos y combustibles, con sus categorías |
| CategoriasMarca | 6 | Automóvil, Fluido, Fuente de Energía, Lubricante, Neumático, Repuesto |
| TiposFuenteEnergia | 6 | Bio, Carbón, Petróleo, Gas Natural, Alcohol, Electricidad |
| FuentesEnergia | 35 | Combustibles y cargas comerciales de Argentina y Uruguay (Nafta Super, Infinia, V-Power, Súper 95 de ANCAP, Max Premium de Puma, GNC, Biodiesel, carga eléctrica convencional / semi-rápida / rápida, ...), con su marca y tipo |
| GruposModelo | 333 | Familias de 44 marcas vendidas en Argentina y Uruguay, actuales y de las últimas décadas |
| ModelosVehiculo | 874 | Una versión por motorización: `Gol Trend 1.6 nafta`, `Hilux 2.8 diésel`, `Dolphin eléctrico` |
| Fluidos | 11 | Aceite de motor (viscosidad según el manual), refrigerante, líquidos de frenos, fluidos de transmisión y dirección, AdBlue, lavaparabrisas |
| Aceites | 15 | Viscosidades SAE de motor y de transmisión (5W-30, 10W-40, 75W-90, ...) |
| Piezas | 50 | Filtros, bujías, correas, frenos, suspensión, batería, escobillas, etc. Con ubicación solo las parrillas |
| Repuestos | 30 | Genéricos, de marca "No especificada": `Filtro de aceite (genérico)` |
| PeriodicidadesMantenimiento | 25 | Una default por repuesto, sin modelo |
| KitsRepuestos | 5 | Service básico, service completo nafta, service completo diésel, distribución y frenos delanteros |
| Neumaticos | 62 | Genéricos por medida: `Genérico 185/65 R15 88H` |
| EntidadesReparadoras | 5 | Una genérica por tipo (`Hogar (por cuenta propia)`, `Taller no especificado`, ...), sin dirección |
| EquipamientosAirbags | 1.024 | Todas las combinaciones posibles de airbags |
| UbicacionesPieza | 4 | Izquierda/derecha × superior/inferior |
| TiposDocumento | 5 | DNI, Libreta de enrolamiento, Libreta cívica, Pasaporte, Documento de viaje Mercosur |
| TiposEntidadReparadora | 5 | Mecánico particular, Taller mecánico, Estación de servicio, Lubricentro, Hogar |
| TiposTelefono | 6 | Casa, Móvil, Trabajo, Fax laboral, Fax personal, Localizador |

El detalle de los nombres y descripciones de los catálogos de tipos está en [Personas y reparadores](02-dominio/personas-y-reparadores.md#catálogos-de-tipos).

Los datos iniciales cumplen las mismas reglas que los datos nuevos: no repiten lo que no se puede repetir, respetan los formatos y no tienen espacios de más (lo verifica `DatosInicialesTests`). En la 0.18.0, la migración `DatosInicialesSinRepetidos` quitó 2 marcas que se repetían con otras mayúsculas (`LAUBER`, `TESLA`) y 10 localidades repetidas en el mismo partido, y le sacó un espacio final a un nombre. Lo que apuntaba a una fila quitada (direcciones, grupos, neumáticos, repuestos, fuentes de energía y categorías) pasó a la que quedó.

## Modelos y recomendaciones

Los nombres se entienden solos (`Gol Trend 1.6 nafta` y no `1.6 nafta`) porque el front muestra y busca los modelos, repuestos y neumáticos por un único campo.

Cada modelo trae sus repuestos y fuentes de energía recomendados, que salen de su motorización. La motorización es un dato interno de la carga: no es una propiedad del modelo.

| Motorización | Repuestos recomendados | Fuentes de energía recomendadas |
| --- | --- | --- |
| Todas | Filtro de habitáculo, líquido de frenos, pastillas delanteras, batería, escobillas delanteras | Según la motorización |
| Nafta e híbrido | Además: aceite de motor, filtros de aceite, aire y combustible, refrigerante y bujías | Naftas súper y premium |
| Híbrido enchufable | Igual que nafta | Naftas y cargas eléctricas |
| GNC | Igual que nafta | GNC y naftas |
| Diésel | Igual que nafta, sin bujías | Solo los diésel premium: el gasoil común no es apto para los motores modernos |
| Eléctrico | Solo los comunes a todas | Cargas eléctricas |

- **Correa de distribución**: existe como repuesto, con su periodicidad y su kit, pero no se recomienda en ningún modelo. Muchos motores usan cadena y el aviso sería falso.
- **Las recomendaciones son genéricas**: no salen del manual de cada modelo. El Administrador las puede ajustar.

### Periodicidades default

Son orientativas. Prevalece la del modelo, si el Administrador la carga.

| Repuesto | Kilómetros | Años |
| --- | --- | --- |
| Aceite de motor y filtro de aceite | 10.000 | 1 |
| Filtro de habitáculo | 15.000 | 1 |
| Filtros de aire y de combustible | 20.000 | 2 |
| Bujías | 40.000 | - |
| Líquido refrigerante, fluido de dirección hidráulica | 60.000 | 3 |
| Líquido de frenos | - | 2 |
| Pastillas de freno delanteras | 40.000 | - |
| Pastillas y cintas de freno traseras | 60.000 | - |
| Discos de freno delanteros | 80.000 | - |
| Discos de freno traseros | 100.000 | - |
| Amortiguadores delanteros y traseros | 80.000 | - |
| Correa y tensor de distribución, bomba de agua, correa de accesorios | 60.000 | 5 |
| Fluido de transmisión automática | 60.000 | 4 |
| Aceite de caja manual | 80.000 | - |
| Batería | - | 4 |
| Escobillas delanteras y trasera | - | 1 |

### De dónde salen los datos

- **Modelos**: los trámites de automotores de Argentina (datos abiertos del DNRPA, noviembre de 2026) y las ventas de Uruguay en 2025 (ACAU). Se cargan los grupos con 30 trámites o más en el mes, y los más vendidos de Uruguay.
- **Motorizaciones**: la cilindrada se tomó del registro y, cuando no la indica, se cotejó con Wikipedia o con fichas técnicas. El registro no informa el combustible: se asignó según el modelo.
- **Geografía**: los barrios de CABA, de la API Georef; las localidades de Uruguay, de GeoNames; los barrios de Montevideo, de Wikipedia.

## Correcciones de datos

| Fecha | Migración | Corrección |
| --- | --- | --- |
| 2026-11-21 | `CorreccionDatosSeedMonedaYTipoDocumento` (eliminada) | Código de la moneda venezolana (VES) y descripción del DNI |

Desde la 0.11.0 las migraciones se reiniciaron: las correcciones ya vienen incluidas en la migración inicial (`InicialPostgreSql`).

## Lo que no se carga

- Vehículos, personas, reparadores, direcciones, talleres concretos ni servicios: son datos de uso.
- Tipos de cambio: varían a diario.
- Presiones de neumáticos, airbags y aceite recomendado por modelo: dependen de cada versión y no se pudieron verificar.
- La carpeta `Documentation/Scripts` tiene un script SQL opcional para PostgreSQL (`SMV - Script Post DataSeed.sql`) con **datos de ejemplo**: dos talleres con su dirección, dos reparadores, un usuario (persona, sin cuenta) y su automóvil. No se ejecuta solo: se corre con `psql` (el comando está en el script) o desde un cliente SQL. Busca los catálogos por nombre y los Ids los asigna la base.

## Cuenta inicial

La primera vez que arranca, si no hay ningún administrador, la API crea la cuenta **`admin` / `admin`**. No es un dato del dominio: vive en las tablas de identidad. Ver [05 - Seguridad](05-seguridad.md#cuenta-inicial).
