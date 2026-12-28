# Api REST con tecnologia OData para la administracion y registro de mantenimientos vehiculares.

La especificacion funcional del sistema (dominio, reglas, endpoints, seguridad, roles, decisiones y pendientes) esta en [specs/](specs/README.md).

## Comenzar:
- Clonar el repositorio.
- Instalar el SDK de .NET 10 o posterior.
- Base de datos PostgreSQL, con Docker (recomendado):
  - Instalar Docker Desktop y abrirlo.
  - Desde la raiz del repositorio: `docker compose up -d`. Levanta PostgreSQL 18 en localhost:5432, con la base `simaveh` y el usuario de desarrollo `simaveh-usr` / `simaveh` (los mismos de `appsettings.Development.json`, sin pasos adicionales).
  - `docker compose down` la detiene; `docker compose down -v` ademas borra los datos.
- Alternativa sin Docker: instalar PostgreSQL y crear el usuario `simaveh-usr` (contrasena `simaveh`) y la base `simaveh` de su propiedad.
- Fuera de desarrollo, la cadena de conexion con contrasena y la clave JWT van en variables de entorno, nunca en el appsettings.json (las user-secrets solo se cargan en desarrollo):
  `ConnectionStrings__DefaultConnection=Host=<servidor>;Port=5432;Database=simaveh;Username=<usuario>;Password=<contrasena>` y `Jwt__Clave=<clave de al menos 32 caracteres>`
- Datos de ejemplo (opcional): `Documentation/Scripts/SMV - Script Post DataSeed.sql`, sobre una base recien creada (instrucciones en el propio script).
- Al ejecutarse la solucion se generaran las tablas del modelo de datos y se inicializaran las tablas "fixture" con los datos necesarios para comenzar a utilizar la API.

## Instalar en la PC:
Para usar SiMaVeh como una aplicacion, sin levantar los proyectos de desarrollo. Requiere Docker Desktop, y `simaveh-ui` clonado al lado de este repositorio.
- Instalar o actualizar: `powershell -ExecutionPolicy Bypass -File instalacion\instalar.ps1`. Instala lo commiteado en `main` y crea el icono "SiMaVeh" en el escritorio y el menu Inicio.
- Datos, backups y restauracion: [specs/08](specs/08-persistencia-y-operacion.md).

## Contrato de la API:
Con la API en ejecucion (por defecto en https://localhost:5001):
- `/openapi.json` y `/openapi.yaml`: contrato OpenAPI 3.0 con todas las operaciones que la API atiende. Sirve para generar clientes y tipos para un frontend (por ejemplo con openapi-typescript, orval o NSwag).
- `/swagger`: Swagger UI para explorar y probar las operaciones desde el navegador.
- `/simaveh/$metadata`: contrato OData (CSDL) con entidades, propiedades, claves y relaciones, para clientes OData nativos.
