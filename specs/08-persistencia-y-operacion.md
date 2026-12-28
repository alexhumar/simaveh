# 08 - Persistencia y operación

## Base de datos

- **PostgreSQL**, con una base llamada `simaveh`. Hasta la versión 0.10.1 era MySQL / MariaDB ([decisiones](decisiones.md)).
- **En desarrollo**, la base corre en Docker: `compose.yaml` levanta PostgreSQL 18 en `localhost:5432` con el usuario `simaveh-usr` / `simaveh` (`docker compose up -d`). Es una credencial fija y versionada, **solo de desarrollo**. Los datos persisten en un volumen hasta `docker compose down -v`.
- Hay dos esquemas lógicos dentro de la misma base:

| Contexto | Contenido | Historial de migraciones |
| --- | --- | --- |
| Dominio (`SiMaVehContext`) | Las tablas de las entidades, las tablas intermedias de relaciones N:M y los datos iniciales | `__EFMigrationsHistory` |
| Identidad (`SiMaVehIdentidadContext`) | Cuentas, roles, claims y tokens de ASP.NET Identity, y los tokens de refresco (`SesionesRefresco`, desde la 0.21.0: solo hashes) | `__EFMigrationsHistoryIdentidad` |

- Herencia **tabla por tipo**: `Vehiculos` + `Automoviles`, `Personas` + `Usuarios` / `Reparadores`, `Recambios` + `Repuestos` / `Kits`, `TargetsMantenimiento` + `Piezas` / `Aceites` / `Fluidos`.
- Relaciones N:M con tabla intermedia propia: `MarcaCategoriaMarca`, `KitRepuesto`, `ModeloVehiculoAceite`, `ModeloVehiculoFuenteEnergia`, `ModeloVehiculoPresionNeumatico`, `ModeloVehiculoRepuesto`, `ReparadorEntidadReparadora`.
- La cuenta guarda el Id de su persona (`UsuarioId`) en la tabla de identidad. No hay clave foránea entre los dos contextos: la consistencia la cuida la API (validaciones al vincular y compensación).
- Reintentos automáticos ante fallas transitorias de conexión.
- **Fechas sin zona horaria**: las fechas del dominio (inicio y fin del servicio reparador, fecha del tipo de cambio) se guardan como `timestamp without time zone`, igual que el `datetime` de MySQL. Se guarda el valor recibido, sin conversión.
- **Ids autogenerados y datos iniciales**: los datos iniciales tienen Id fijos. Después de insertarlos, la migración lleva la secuencia de cada tabla al mayor Id cargado, para que las altas siguientes no choquen con ellos.
- **Comparaciones de texto sensibles a mayúsculas**: PostgreSQL distingue mayúsculas y minúsculas. Por ejemplo, `$filter=Nombre eq 'argentina'` no encuentra "Argentina" (con MySQL sí lo encontraba). El login no se ve afectado: Identity compara nombres normalizados. Para buscar sin distinguir mayúsculas, el `$filter` usa `tolower`, como hace el front: `contains(tolower(Nombre),'peu')`.
- **Pruebas contra la base real**: la suite end-to-end (`simaveh-e2e`) levanta la API sobre un PostgreSQL propio, con una base nueva en cada corrida, y la usa desde el front. Así prueba el arranque, las migraciones, los datos iniciales, las escrituras (altas, ediciones, bajas, `$ref` y altas desde el padre) con las cuentas de los dos roles y las fechas, que vuelven tal como se guardaron.

### Borrado

- Las relaciones son opcionales (claves foráneas que aceptan nulos). Las tablas intermedias y las de los tipos concretos se borran en cascada con su entidad.
- **Algo referenciado no se borra** (decisión del 2026-12-26, ver [decisiones](decisiones.md)). Si otras entidades lo referencian por una relación 1:N (una Marca con grupos de modelo, un Automóvil con servicios, un País con provincias), el borrado responde **409** y dice qué lo bloquea: "No se puede borrar porque está relacionado con: grupos de modelo, neumáticos. Primero hay que quitar o reasignar esas relaciones.". No se borra nada en cascada ni queda ninguna referencia en nulo.
  - Cuentan también los datos de otros usuarios, aunque la cuenta no los vea. El mensaje nombra solo el tipo.
  - Un Usuario vinculado a una cuenta tampoco se borra ("cuentas").
  - Los vínculos N:M (las categorías de una marca, los repuestos de un kit, las recomendaciones de un modelo) no impiden borrar: se quitan solos.
- La API lo verifica antes de borrar (`VerificadorBorrado`, a partir de las relaciones del modelo de EF). Si un alta simultánea se le escapa, lo rechaza la base: las claves foráneas son `NO ACTION` y EF no les pone nulo a los dependientes que tenga cargados (`ConvencionBorradoRestringido`). En ese caso el 409 tiene el mensaje genérico "El registro está relacionado con otros datos: ...".

## Arranque

Antes de atender pedidos, la API:

1. Aplica las migraciones pendientes del dominio, incluidos los datos iniciales.
2. Aplica las migraciones pendientes de identidad.
3. Crea los roles `Administrador` y `Usuario` si no existen.
4. Crea la cuenta inicial `admin` / `admin` si no hay ningún administrador ([05](05-seguridad.md#cuenta-inicial)).
5. Valida la configuración del token, la del límite de intentos de login, la de CORS y la de los proxies. Sin una clave JWT válida, fuera de desarrollo, o con un valor inválido en las demás, la API no arranca.

Con una base vacía, el primer arranque deja el sistema listo para usar.

## Configuración

| Clave | Descripción | Dónde |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Cadena de conexión a la base. En desarrollo, `appsettings.Development.json` trae la completa del contenedor de Docker (`simaveh-usr` / `simaveh`). `appsettings.json` trae una sin contraseña. **Fuera de desarrollo, la contraseña es secreta.** | Desarrollo: `appsettings.Development.json` (user-secrets o variables de entorno tienen prioridad). Otros ambientes: variable de entorno `ConnectionStrings__DefaultConnection` (las user-secrets solo se cargan en desarrollo). |
| `Jwt:Clave` | Clave de firma de tokens, ≥ 32 caracteres. **Secreta.** | Variable de entorno `Jwt__Clave`. En desarrollo, también user-secrets; si falta, se genera una efímera. |
| `Jwt:Emisor`, `Jwt:Audiencia` | Por defecto `SiMaVeh` | Opcional |
| `Jwt:MinutosExpiracion` | Vigencia del token de acceso, en minutos. Por defecto 30 (hasta la 0.20.0, 480). Mayor que cero. | Opcional |
| `Jwt:DiasRefresco` | Vigencia del token de refresco sin uso, en días. Por defecto 7. Mayor que cero. | Opcional |
| `AdministradorInicial:Usuario` / `:Password` | Por defecto `admin` / `admin` | Opcional |
| `LimiteLogin:Intentos` / `:VentanaSegundos` | Intentos de login por IP en cada ventana. Por defecto 10 por cada 60 segundos ([05](05-seguridad.md#login)) | Opcional |
| `Logs:Carpeta` | Carpeta de los archivos de log ([Logs](#logs)). Por defecto, `logs` junto a la API (hasta la 0.21.0, `c:\Logs\SiMaVeh`). | Opcional |
| `Cors:Origenes` | Orígenes desde los que un navegador puede llamar a la API (esquema, host y puerto, sin barra final: `https://simaveh.ejemplo.com`). Vacía (por defecto), no hay CORS: el front se sirve desde el mismo origen o detrás de un proxy que los une. No se acepta `*`; un origen inválido impide arrancar. | Opcional. Es una lista: en variables de entorno, `Cors__Origenes__0`, `Cors__Origenes__1`, ... |
| `Proxy:Conocidos` / `Proxy:Redes` | Proxies inversos de confianza: direcciones IP (`10.0.0.5`) y redes en notación CIDR (`10.0.0.0/8`). Solo de ellos se aceptan `X-Forwarded-For` (la IP del cliente, que usa el límite de intentos de login) y `X-Forwarded-Proto`. Vacías (por defecto), esos encabezados se ignoran. Un valor inválido impide arrancar. | Opcional. Listas, como `Cors:Origenes` |
| `AvisosMantenimiento:KilometrosAnticipacion` / `:DiasAnticipacion` | Cuándo un mantenimiento pasa a estar "Próximo": faltan a lo sumo estos kilómetros o estos días. Por defecto 1000 y 30; no pueden ser negativos (si lo son, la API no arranca) ([02](02-dominio/mantenimiento.md#próximos-mantenimientos)) | Opcional |

## Logs

- NLog, en dos destinos, dentro de la carpeta `Logs:Carpeta` (por defecto, `logs` junto a la API):
  - `SMV_LogFile.log`: los logs propios, de cualquier nivel, y los de Microsoft y System desde Info.
  - `SMV_OWN_LogFile.log`: lo mismo, sin el detalle informativo de Microsoft.
  - Rotan por día a la subcarpeta `archives`, y se conservan 30 días.
- El log interno de NLog (sus propios errores) va siempre a `logs/nlog-interno.txt` junto a la API: NLog se configura antes de leer la configuración de la aplicación.
- Los logs Debug y Trace de Microsoft y System (por ejemplo, cada consulta de EF Core) se descartan.
- El destino en la tabla `Log` de la base se quitó en la 0.11.0: dependía de un proveedor MySQL que no estaba instalado, y la tabla no la creaban las migraciones.
- Al arrancar se registra la versión de la aplicación.
- Los errores no controlados se registran y el cliente recibe un 500 genérico, en JSON ([04](04-api-odata.md#errores)). Los pedidos que corta el cliente se registran como información, no como error.

## Ambientes

| Ambiente | URL |
| --- | --- |
| Desarrollo (IIS Express) | `https://localhost:44340` |
| Desarrollo (Kestrel) | `https://localhost:5001`, `http://localhost:5000` |

Al iniciar en desarrollo, el navegador abre **Swagger UI** (`/swagger`). Es anónimo, y desde ahí se hace el login (`POST /auth/login`) y se prueban las operaciones. La raíz de OData (`/simaveh`) exige sesión.

**Sin definir**: el ambiente productivo (hosting y certificados). Para un front en otro dominio se configura `Cors:Origenes`, y detrás de un proxy inverso, `Proxy:Conocidos` o `Proxy:Redes` ([Configuración](#configuración)).
