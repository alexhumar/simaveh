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
| Instalado en la PC (Docker) | `http://localhost:8090` (el front y la API) |

Al iniciar en desarrollo, el navegador abre **Swagger UI** (`/swagger`). Es anónimo, y desde ahí se hace el login (`POST /auth/login`) y se prueban las operaciones. La raíz de OData (`/simaveh`) exige sesión.

**Sin definir**: el ambiente productivo en un servidor (hosting y certificados). Para un front en otro dominio se configura `Cors:Origenes`, y detrás de un proxy inverso, `Proxy:Conocidos` o `Proxy:Redes` ([Configuración](#configuración)).

## Front servido por la API

Si la carpeta `wwwroot` tiene el front compilado (`index.html`), la API lo sirve en su mismo origen, sin CORS ni proxy. Es lo que hace la versión instalada. En desarrollo no hay `wwwroot` y nada cambia: el front corre con `ng serve`.

- Las rutas de las pantallas (`/`, `/marcas/1`) responden la página del front, sin sesión: la pantalla la resuelve el navegador, y los datos los sigue pidiendo con el token.
- Las rutas de la API (`/simaveh`, `/auth`, `/version`, `/mantenimientos-proximos`, `/swagger`) y los contratos no cambian: una inexistente no responde la página del front. Una ruta nueva fuera de esos prefijos se agrega a `UriConstants.PrefijosApi` (hay un test que lo controla).
- La página se revalida en cada carga, para que una actualización se vea enseguida.

## Instalación en una PC

SiMaVeh se instala como una aplicación de Windows con Docker Desktop. Los archivos están en `instalacion/`.

| Contenedor (proyecto `simaveh-app`) | Qué hace |
| --- | --- |
| `app` | La API con el front, en `http://localhost:8090`. Solo se accede desde la misma PC, no desde la red. |
| `postgres` | PostgreSQL 18, sin puerto hacia Windows. Los datos están en el volumen `simaveh-app-datos`. |
| `backup` | El backup diario. |

Es independiente de la base de desarrollo y de la suite e2e: tiene su propio volumen, su red y su puerto.

- **Instalar o actualizar** (es el mismo comando, y conserva los datos): `powershell -ExecutionPolicy Bypass -File instalacion\instalar.ps1`. Instala lo commiteado en `main` de `simaveh` y `simaveh-ui`; con `-RamaApi` y `-RamaUi` se elige otra rama o un tag.
- **Carpeta de la instalación**: `%USERPROFILE%\SiMaVeh`. Su `.env` tiene el puerto, la versión, la contraseña de la base y la clave JWT, que se generan al azar la primera vez. **No borrarlo**: sin la contraseña no se abre la base.
- **Abrir**: el ícono "SiMaVeh" del escritorio o del menú Inicio abre una ventana propia (Edge en modo aplicación). Si Docker todavía no arrancó, lo inicia y espera hasta 3 minutos.
- **Arranque con la PC**: los contenedores se levantan con Docker Desktop, que se inicia al entrar a la sesión de Windows si tiene activado "Start Docker Desktop when you sign in".
- **Zona horaria**: Argentina (`ZONA_HORARIA` en el `.env`). Los próximos mantenimientos se calculan con la fecha local.
- **Primera vez**: base limpia, con los datos iniciales y la cuenta `admin` / `admin`.

### Backups

- **Diario**: cuando el último tiene más de un día, mientras la PC está prendida. También se hace uno antes de cada actualización y de cada restauración.
- Quedan en `%USERPROFILE%\SiMaVeh\backups` (se cambia con `CARPETA_BACKUPS` en el `.env`), los 14 últimos de cada tipo. Por defecto están en el mismo disco que la base: **no cubren una rotura del disco**.
- **Restaurar**: `powershell -ExecutionPolicy Bypass -File %USERPROFILE%\SiMaVeh\restaurar.ps1 <archivo>`; sin archivo, muestra los que hay. Reemplaza todos los datos. Si el backup está dañado, la base actual no se toca.
- Reiniciar la PC, actualizar o recrear los contenedores no borra los datos, tampoco `docker compose down -v`. Los borran un `docker volume rm simaveh-app-datos` o restablecer Docker Desktop de fábrica.
- **Volver a una versión anterior**: poner esa `VERSION` en el `.env` y ejecutar `docker compose up -d` en la carpeta de la instalación. Si la versión nueva migró la base, además hay que restaurar el backup `antes-de-actualizar`.
