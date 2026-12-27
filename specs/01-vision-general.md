# 01 - Visión general

## Propósito

SiMaVeh registra los **mantenimientos de vehículos**: quién es el dueño de cada vehículo, qué servicios se le hicieron, en qué taller o con qué mecánico, qué se reparó o reemplazó y cuánto costó. Además, mantiene los **catálogos técnicos** que dan contexto a esos registros: marcas, modelos, repuestos, aceites, neumáticos, presiones recomendadas y periodicidades de mantenimiento. También incluye la geografía (Argentina y Uruguay) y las monedas.

El sistema es una **API REST OData** (servidor) más una interfaz web (repositorio `simaveh-ui`) que la consume.

## Actores

| Actor | Qué hace |
| --- | --- |
| **Administrador** | Gestiona todo: catálogos, geografía, monedas, talleres, reparadores, personas, vehículos de cualquiera y cuentas de acceso. |
| **Usuario** | Dueño de vehículos. Gestiona solo lo suyo: sus automóviles, los servicios y mantenimientos de esos automóviles, sus teléfonos y su perfil. Consulta el resto (catálogos, talleres, reparadores) en modo lectura. |
| **Visitante** (sin sesión) | Solo puede iniciar sesión, consultar la versión y descargar el contrato de la API. |

Una **cuenta de acceso** (usuario y contraseña) tiene uno de los dos roles. Una cuenta de rol Usuario está vinculada a una **persona** del dominio (entidad `Usuario`): esa vinculación define cuáles son "sus" datos. Ver [06 - Roles y propiedad](06-roles-y-propiedad.md) y [07 - Cuentas](07-cuentas.md).

## Glosario

| Término | Significado |
| --- | --- |
| **Vehículo** | Tipo abstracto. Hoy el único tipo concreto es **Automóvil**. Pertenece a un Usuario (su dueño). |
| **Servicio reparador** | Una visita del vehículo a un taller (entidad reparadora): fechas, kilometraje, costo de mano de obra. Agrupa mantenimientos. |
| **Mantenimiento** | Una acción concreta dentro de un servicio: reparación o reemplazo de un recambio, con su costo y el reparador que la hizo. |
| **Entidad reparadora** | Lugar o prestador donde se hace el servicio: taller mecánico, lubricentro, estación de servicio, mecánico particular u "hogar" (lo hace el propio dueño). |
| **Reparador** | Persona que trabaja en una o más entidades reparadoras. |
| **Persona** | Tipo abstracto con nombre, apellido, documento y teléfonos. Tipos concretos: **Usuario** (dueño de vehículos) y **Reparador**. |
| **Recambio** | Tipo abstracto de lo que se coloca en un vehículo. Tipos concretos: **Repuesto** (pieza con código) y **Kit** de repuestos. |
| **Target de mantenimiento** | Tipo abstracto de "lo que se mantiene": **Pieza**, **Aceite** o **Fluido**. Un repuesto apunta a un target. |
| **Periodicidad de mantenimiento** | Cada cuántos km / días / meses / años hay que mantener un repuesto, en general o para un modelo de vehículo. |
| **Modelo de vehículo** | Versión concreta (ej. "XT") dentro de un **grupo de modelo** (ej. "206") de una marca. Tiene recomendaciones: aceites, fuentes de energía, repuestos y presiones de neumáticos. |
| **Fuente de energía** | Combustible o carga comercial concreta (ej. "Nafta Super", "GNC"), de un **tipo de fuente de energía** (petróleo, gas natural, electricidad...). |
| **Entity set** | Nombre plural con el que la API expone cada entidad en la URL (`/simaveh/Automoviles`). |
| **`$ref`** | Operación OData para asignar o quitar una relación entre dos entidades existentes. |
| **Alta desde el padre** | Crear una entidad hija ya vinculada a su padre (`POST /Automoviles(5)/ServiciosReparadores`). |

## Arquitectura

```
Interfaz web (simaveh-ui) ──HTTP/JSON──► SiMaVeh.Api ──► SiMaVeh.DataAccess ──► PostgreSQL
                                             │                 │
                                             └──► SiMaVeh.Domain ◄┘
```

| Capa | Responsabilidad |
| --- | --- |
| **Domain** | Entidades, relaciones bidireccionales, validaciones (FluentValidation), enums, cálculo de claves, datos iniciales (fixtures). |
| **DataAccess** | Persistencia con EF Core (contexto del dominio y contexto de identidad), filtros de propiedad por cuenta, seed, migraciones, operaciones de relaciones. |
| **Api** | Endpoints OData y de autenticación, seguridad (JWT, roles, propiedad), contrato OpenAPI, manejo de errores. |

Tecnologías: .NET 10 (LTS), ASP.NET Core, OData 9, EF Core 10 con Npgsql (PostgreSQL), ASP.NET Identity, JWT, FluentValidation, Lamar (inyección de dependencias), NLog, xUnit v3.

## Principios del modelo

- **Igualdad por identidad**: dos entidades son la misma si son del mismo tipo y tienen el mismo Id. Una entidad sin Id (todavía no guardada) solo es igual a sí misma. Que dos registros tengan el mismo nombre **no** los hace iguales. Lo que no se puede repetir (nombres de catálogos, documentos, patentes) lo controla la API al guardar ([02 - Dominio](02-dominio/README.md)).
- **Relaciones consistentes en ambos lados**: cambiar la provincia de un partido lo quita de la provincia anterior y lo agrega a la nueva. Lo mismo vale para todas las relaciones bidireccionales.
- **Las relaciones no viajan en el cuerpo** de un alta o modificación: primero se crea la entidad y después se asignan sus relaciones con `$ref`. La excepción son las altas desde el padre. Ver [04 - API OData](04-api-odata.md).
- **Lo ajeno no existe**: para una cuenta de rol Usuario, los datos de otros usuarios responden 404, como si no existieran.
