# Api REST con tecnologia OData para la administracion y registro de mantenimientos vehiculares.

La especificacion funcional del sistema (dominio, reglas, endpoints, seguridad, roles, decisiones y pendientes) esta en [specs/](specs/README.md).

## Comenzar:
- Clonar el repositorio.
- Instalar el SDK de .NET 10 o posterior.
- Instalar PostgreSQL.
- Configurar un usuario especifico para no utilizar el usuario postgres, si se considera pertinente.
- Crear en el motor una base de datos denominada: simaveh.
- Configurar la cadena de conexion, con su contrasena, en user-secrets (no en el appsettings.json):
  `dotnet user-secrets set ConnectionStrings:DefaultConnection "Host=localhost;Port=5432;Database=simaveh;Username=postgres;Password=<contrasena>" --project SiMaVeh.Api`
- Al ejecutarse la solucion se generaran las tablas del modelo de datos y se inicializaran las tablas "fixture" con los datos necesarios para comenzar a utilizar la API.

## Contrato de la API:
Con la API en ejecucion (por defecto en https://localhost:5001):
- `/openapi.json` y `/openapi.yaml`: contrato OpenAPI 3.0 con todas las operaciones que la API atiende. Sirve para generar clientes y tipos para un frontend (por ejemplo con openapi-typescript, orval o NSwag).
- `/swagger`: Swagger UI para explorar y probar las operaciones desde el navegador.
- `/simaveh/$metadata`: contrato OData (CSDL) con entidades, propiedades, claves y relaciones, para clientes OData nativos.
