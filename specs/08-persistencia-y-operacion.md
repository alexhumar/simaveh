# 08 - Persistencia y operación

## Base de datos

- **MySQL / MariaDB** (probada con MariaDB 12.3), con una base llamada `simaveh`. La versión del motor se detecta sola al conectar, así que la base tiene que estar accesible incluso para arrancar.
- Hay dos esquemas lógicos dentro de la misma base:

| Contexto | Contenido | Historial de migraciones |
| --- | --- | --- |
| Dominio (`SiMaVehContext`) | Las tablas de las entidades, las tablas intermedias de relaciones N:M y los datos iniciales | `__EFMigrationsHistory` |
| Identidad (`SiMaVehIdentidadContext`) | Cuentas, roles, claims y tokens de ASP.NET Identity | `__EFMigrationsHistoryIdentidad` |

- Herencia **tabla por tipo**: `Vehiculos` + `Automoviles`, `Personas` + `Usuarios` / `Reparadores`, `Recambios` + `Repuestos` / `Kits`, `TargetsMantenimiento` + `Piezas` / `Aceites` / `Fluidos`.
- Relaciones N:M con tabla intermedia propia: `MarcaCategoriaMarca`, `KitRepuesto`, `ModeloVehiculoAceite`, `ModeloVehiculoFuenteEnergia`, `ModeloVehiculoPresionNeumatico`, `ModeloVehiculoRepuesto`, `ReparadorEntidadReparadora`.
- La cuenta guarda el Id de su persona (`UsuarioId`) en la tabla de identidad. No hay clave foránea entre los dos contextos: la consistencia la cuida la API (validaciones al vincular y compensación).
- Reintentos automáticos ante fallas transitorias de conexión.

### Borrado

- Las relaciones son opcionales (claves foráneas que aceptan nulos). Las tablas intermedias y las de los tipos concretos se borran en cascada con su entidad.
- **Sin definir**: qué pasa al borrar una entidad referenciada por otras (por ejemplo, una Marca con grupos de modelo). Depende de si EF tiene cargados los dependientes: puede quedar la referencia en nulo o fallar por la clave foránea (500). No hay regla de negocio explícita. Ver [pendientes](pendientes.md).

## Arranque

Antes de atender pedidos, la API:

1. Aplica las migraciones pendientes del dominio, incluidos los datos iniciales.
2. Aplica las migraciones pendientes de identidad.
3. Crea los roles `Administrador` y `Usuario` si no existen.
4. Crea la cuenta inicial `admin` / `admin` si no hay ningún administrador ([05](05-seguridad.md#cuenta-inicial)).
5. Valida la configuración del token. Sin una clave JWT válida, fuera de desarrollo, la API no arranca.

Con una base vacía, el primer arranque deja el sistema listo para usar.

## Configuración

| Clave | Descripción | Dónde |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Cadena de conexión a la base | `appsettings.json` (ver [pendientes](pendientes.md)) |
| `Jwt:Clave` | Clave de firma de tokens, ≥ 32 caracteres. **Secreta.** | user-secrets o variable de entorno `Jwt__Clave` |
| `Jwt:Emisor`, `Jwt:Audiencia` | Por defecto `SiMaVeh` | Opcional |
| `Jwt:MinutosExpiracion` | Por defecto 480 | Opcional |
| `AdministradorInicial:Usuario` / `:Password` | Por defecto `admin` / `admin` | Opcional |

## Logs

- NLog, en tres destinos:
  - `c:\Logs\SiMaVeh\SMV_LogFile.log`: todo.
  - `c:\Logs\SiMaVeh\SMV_OWN_LogFile.log`: todo, sin el detalle informativo de Microsoft.
  - Tabla `Log` de la base: advertencias y errores. La tabla se crea con el script `Documentation/Scripts/SMV_0.6/1.SMV_CREATE_TABLE_LOG.sql`; no la crean las migraciones.
- Al arrancar se registra la versión de la aplicación.
- Los errores no controlados se registran y el cliente recibe un 500 genérico ([04](04-api-odata.md#errores)).

## Ambientes

| Ambiente | URL |
| --- | --- |
| Desarrollo (IIS Express) | `https://localhost:44340` |
| Desarrollo (Kestrel) | `https://localhost:5001`, `http://localhost:5000` |

Al iniciar en desarrollo, el navegador abre **Swagger UI** (`/swagger`). Es anónimo, y desde ahí se hace el login (`POST /auth/login`) y se prueban las operaciones. La raíz de OData (`/simaveh`) exige sesión.

**Sin definir**: el ambiente productivo (hosting, CORS para un front en otro dominio, certificados).
