# 09 - Versionado

## Política

- [Semantic Versioning](https://semver.org/lang/es/). La versión se define una sola vez para toda la solución (`Directory.Build.props`) y se consulta en `GET /version`.
- En desarrollo inicial (`0.y.z`):
  - **MINOR** para funcionalidad nueva o cambios de contrato.
  - **PATCH** para correcciones.
- Publicar una versión es pasarla de `develop` a `main` con un PR desde la rama `merge-develop-main-<versión>`, y crear el tag `SMV_<MAYOR>.<MENOR>.<PARCHE>` (por ejemplo `SMV_0.12.0`) sobre el commit de ese merge. Hasta la 0.7 los tags no llevaban el parche. Lo automatiza el skill `publicar-version`.
- El front indica qué versión mínima de la API necesita (en sus specs y su README).

## Historial

| Versión | Fecha | Contenido |
| --- | --- | --- |
| 0.1 – 0.5 | 2020-06 a 2020-08 | Modelo de dominio, validaciones básicas, relaciones `$ref`, migraciones y carga de datos iniciales: geografía de Argentina y Uruguay, monedas, marcas y catálogos. Paso a .NET Core 3.1. |
| 0.6 | 2023-01 | Mejoras y scripts de soporte (tabla de log, datos de ejemplo) |
| 0.7 | 2023-01 | Reubicación del modelo OData en el proyecto Api. Después, actualización a .NET 8 (2024-04). |
| 0.8.0 | 2026-11-21 | Reorganización del código (inyección de dependencias, autodescubrimiento), igualdad por identidad, corrección de datos iniciales (VES, DNI), tests unitarios de Domain y DataAccess (xUnit v3) |
| 0.8.1 | 2026-11-21 | Contrato OpenAPI (`/openapi.json`, `/openapi.yaml`) y Swagger UI |
| 0.9.0 | 2026-12-02 | **Etapa 1 de roles**: login con JWT, cuentas (ASP.NET Identity), roles Administrador / Usuario, matriz de permisos por entity set, cuenta inicial `admin` y `x-simaveh-roles` en el contrato |
| 0.9.1 | 2026-12-02 | La sesión se corta al instante ante cambios en la cuenta (security stamp), clave JWT validada al iniciar, modificación de cuentas atómica, mejoras de diseño (servicios inyectables) |
| 0.10.0 | 2026-12-04 | **Etapa 2 de roles**: cada Usuario ve y gestiona solo lo suyo (filtros por cuenta), matriz por operación, altas desde el padre, dueño automático del automóvil, vínculo obligatorio de las cuentas de rol Usuario |
| **0.10.1** | 2026-12-04 | Corrección: las navegaciones de colección a un tipo abstracto (`Usuarios(k)/Vehiculos`) rechazaban `$top`, `$count`, `$filter` y `$orderby` (400 "The limit of '0' for Top query has been exceeded"). Los tipos abstractos ahora tienen las mismas opciones de consulta que los concretos. |
| **0.11.0** | 2026-12-05 | **.NET 10 (LTS) y PostgreSQL**: paso de .NET 8 (sin soporte) a .NET 10 y EF Core 10; la base pasa de MySQL / MariaDB a PostgreSQL. Las migraciones se reinician, con una inicial por contexto. Las comparaciones de texto pasan a distinguir mayúsculas. Base de desarrollo en Docker Compose. Limpieza: hosting con `WebApplication`, configuración y pipeline compartidos con los tests (que ahora incluyen el middleware de excepciones), código sin uso y script de datos de ejemplo para PostgreSQL. Correcciones de la revisión final: los cuerpos de POST/PUT/PATCH con relaciones responden 400; PATCH valida la entidad resultante y no admite cambiar el `Id`; los enlaces de `$ref` de otro tipo, sin clave o mal formados responden 400 (antes, otro tipo se aceptaba con su clave y los demás daban 500). Cambios del contrato HTTP: el 500 pasa a ser una lista JSON y el login responde 429 al superar el límite de intentos por IP. Los logs de Microsoft se registran desde Info. |
| **0.12.0** | 2026-12-07 | **Próximos mantenimientos**: `GET /mantenimientos-proximos` calcula qué repuestos de cada vehículo están vencidos, próximos o al día, por kilómetros o por tiempo (lo que ocurra primero). Los plazos de `PeriodicidadMantenimiento` pasan a ser opcionales, con al menos uno (migración `PeriodicidadOpcional`). Umbrales configurables en `AvisosMantenimiento`. Además, cada servicio reparador sube el kilometraje de su vehículo si tiene más kilómetros, y la migración `KilometrajeDesdeServicios` lo aplica a los datos existentes. |
| **0.12.1** | 2026-12-10 | Correcciones encontradas por la suite e2e: `POST Marcas(k)/Categorias/$ref` y `PUT ServiciosReparadores(k)/Vehiculo/$ref` respondían 501, y borrar un registro referenciado por otros (una Marca con grupos de modelo) respondía 500; ahora responde 409 con un mensaje que explica el motivo. |
| **0.12.2** | 2026-12-19 | **Actualización de los paquetes de terceros**, dentro de .NET 10: OData 9.5, Microsoft.OpenApi 2, FluentValidation 12 (con un filtro de validación propio) y NLog 6. Sin cambios de funcionalidad ni del cliente que genera el front. En las respuestas, las tildes de los mensajes de error en JSON van sin escapar y `$metadata` escribe `Scale="variable"` en minúscula. |
| **0.13.0** | 2026-12-19 | **Catálogos iniciales**: la base arranca con 333 grupos y 874 modelos de vehículo (con sus repuestos y combustibles recomendados), piezas, fluidos, aceites, repuestos genéricos con su periodicidad, kits de service, neumáticos por medida y entidades reparadoras genéricas. Se agregan CABA, las localidades de Uruguay, 10 marcas y los combustibles de ANCAP y Puma (migración `CatalogosIniciales`). El contrato no cambia. |
| **0.14.0** | 2026-12-20 | **Reglas de validación en el contrato**: los esquemas publican las reglas de los validadores del dominio. Los textos obligatorios dejan de figurar como opcionales (`nullable: false`, `minLength: 1`) y se publican los mínimos (`exclusiveMinimum` en los "mayor que"), los largos máximos y las reglas entre campos, en las extensiones `x-simaveh-comparaciones` (fecha de fin de un servicio) y `x-simaveh-al-menos-uno` (plazos de la periodicidad). La validación de la API no cambia. |
| **0.15.0** | 2026-12-20 | **Tamaño de página en el contrato**: cada operación de colección que pagina desde el servidor publica su máximo de elementos por respuesta (25) en la extensión `x-simaveh-tamanio-pagina`. El límite no cambia. |
| **0.16.0** | 2026-12-20 | **Un solo formato de error**: todo error con cuerpo es una lista JSON de mensajes (`["mensaje", ...]`), también en las rutas OData. Cambio del contrato HTTP: el 400 de las rutas OData deja de llegar como `{ "@odata.context", "value": [...] }`; el de un enlace de `$ref` inválido, sin cuerpo, explica el motivo; el de un PUT con otro Id, también; el de una opción de consulta inválida (`$filter`, `$top`, ...) deja el formato de error de OData y el stack trace, y responde solo su mensaje. El contrato declara el 400 en los `$ref` y en las operaciones con opciones de consulta, y la respuesta `default` con la lista. |

Compatibilidad con el front (`simaveh-ui`): la UI 0.4.x requiere la API 0.9.1 o posterior, la UI 0.5.0 requiere la API 0.10.0 o posterior, y la UI 0.6.0 requiere la API 0.12.0 o posterior.
