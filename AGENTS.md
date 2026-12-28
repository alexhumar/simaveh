# AGENTS.md

Este archivo orienta a los agentes de código (Claude Code, Codex, Copilot, Cursor, etc.) al trabajar con el código de este repositorio.

## Descripción general

SiMaVeh es una API REST OData en ASP.NET Core (.NET 10, LTS) para la administración y el registro de mantenimientos vehiculares. El código, los identificadores, los comentarios y los mensajes de commit están en español; respetar esa convención.

## Specs

[specs/](specs/README.md) es la especificación funcional del sistema: dominio, reglas, datos iniciales, endpoints, seguridad, roles, cuentas, decisiones y pendientes. Está escrita para que el responsable del proyecto consulte **qué** hace el sistema y **por qué**. Este archivo describe el **cómo**.

- **Todo cambio de comportamiento actualiza la spec en el mismo cambio**: entidades, propiedades, validaciones, relaciones, endpoints, permisos, mensajes, configuración o datos iniciales.
- **Toda decisión tomada con el usuario** se agrega a [specs/decisiones.md](specs/decisiones.md), con fecha y motivo.
- Lo que quede sin definir va a [specs/pendientes.md](specs/pendientes.md). Al resolverlo, se saca de ahí.
- Al subir la versión, se agrega la fila en [specs/09-versionado.md](specs/09-versionado.md).
- Si el cambio afecta lo que muestra el front (contrato, permisos, mensajes), avisar que hay que revisar también `simaveh-ui/specs/`.
- Las specs no inventan reglas: lo que el código no define se marca como **Sin definir**.

## Comandos

```bash
docker compose up -d                        # PostgreSQL 18 de desarrollo en localhost:5432 (simaveh-usr/simaveh); down -v borra los datos
dotnet build SiMaVeh.sln
dotnet run --project SiMaVeh.Api            # abre Swagger UI: https://localhost:5001/swagger (OData: /simaveh, requiere sesión; contrato: /openapi.json; login: POST /auth/login, admin/admin)
dotnet tool restore                         # herramientas locales (dotnet-ef)
dotnet test SiMaVeh.sln                                                    # todos los tests
dotnet test SiMaVeh.Domain.Test --filter "FullyQualifiedName~IgualdadTests"  # una clase de tests
dotnet test SiMaVeh.sln -s coverlet.runsettings --collect:"XPlat Code Coverage"   # cobertura (excluye las migraciones y los proyectos de test)
```

### Versión
- La versión de la aplicación se define una sola vez, en `<Version>` de [Directory.Build.props](Directory.Build.props) (SemVer, por ejemplo `0.8.0`), y se aplica a todos los proyectos. El SDK agrega el hash del commit a la `InformationalVersion` (`0.8.0+<hash>`).
- En ejecución, la versión se consulta en `GET /version` (`VersionController`, fuera del prefijo OData) y figura en el log de inicio. Se lee mediante `IInformacionVersion` (`Utils/InformacionVersion`).
- Para publicar una versión (PR de `develop` a `main`, merge y tag `SMV_<MAYOR>.<MENOR>.<PARCHE>` sobre `main`): skill `publicar-version`. Solo a pedido del usuario.
- **Versiones de los paquetes** (criterio del usuario, conservador): línea mayor con más de 6 meses, versión con más de 60 días publicada, sin vulnerabilidades (`dotnet list SiMaVeh.sln package --vulnerable --include-transitive`) y con soporte alineado a .NET 10. Nada recién publicado ni en preview. Lo postergado está en `specs/pendientes.md`.

### Tests
- xUnit v3 con el paquete `xunit.v3.mtp-off`: corre sobre VSTest (`dotnet test` clásico + coverlet.collector), compatible con el SDK 10 y posteriores. No cambiarlo por `xunit.v3` sin optar por Microsoft Testing Platform: desde el SDK 10, `dotnet test` falla.
- `SiMaVeh.Domain.Test`: lógica de negocio. `Helpers/Crear` es la fábrica de entidades válidas. Las relaciones bidireccionales heredan de `RelacionBidireccionalTests<TPadre, THijo>`, que es una base genérica con todos los casos; las unidireccionales, la igualdad, los `ToString` y los validadores son theories con un diccionario de casos indexado por nombre. Hay tests de integridad de los fixtures de seed (`Fixtures/FixturesTests`) y de autodescubrimiento en el `DomainRegistry`.
- `SiMaVeh.DataAccess.Test`: `Helpers/BaseDatosEnMemoria` usa EF InMemory con el contenedor real; `EnNuevoScope` verifica que los cambios quedaron persistidos. `Helpers/ModeloPostgreSql` construye los contextos (dominio e Identity) con Npgsql sin conectarse, y expone el modelo de diseño, que incluye los datos de seed. Con él se verifican tablas, claves, seed y migraciones: `MigracionesTests` controla que no haya cambios del modelo sin migrar y que las secuencias se sincronicen después del seed.
- `SiMaVeh.Api.Test`: tests de la capa Api. Para pruebas HTTP se usa un host en memoria (TestServer) con la misma configuración de MVC/OData y el mismo pipeline que `Program`, sin base de datos (ver `VersionTests` y `Helpers/HostDePrueba`). Ese host necesita registrar como application part el ensamblado de Microsoft.AspNetCore.OData para que `$metadata` responda.
- Los defectos conocidos del código o de los datos se documentan como `[Fact(Skip = "BUG: ...")]`, con el comportamiento correcto como aserción. Al corregir un defecto, quitar el `Skip` del test correspondiente.

### Base de datos / migraciones

- Requiere PostgreSQL con una base de datos llamada `simaveh`. Proveedor: Npgsql (`UseNpgsql`), y generar migraciones no requiere conexión.
- En desarrollo, la base la levanta [compose.yaml](compose.yaml) (`docker compose up -d`) con la credencial fija de desarrollo `simaveh-usr` / `simaveh`. Es la misma de [SiMaVeh.Api/appsettings.Development.json](SiMaVeh.Api/appsettings.Development.json), así que no hace falta configurar nada más.
- El connection string es `ConnectionStrings:DefaultConnection`. [SiMaVeh.Api/appsettings.json](SiMaVeh.Api/appsettings.json) trae uno sin contraseña.
  - Fuera de desarrollo, el completo va en una variable de entorno (`ConnectionStrings__DefaultConnection`), nunca en `appsettings`. Las user-secrets solo se cargan en el entorno Development.
  - En desarrollo, user-secrets y variables de entorno tienen prioridad sobre `appsettings.Development.json`.
- Al iniciar, el servicio `Inicializacion/InicializadorBaseDatos` (un `IHostedService`, que corre antes de atender pedidos) aplica las migraciones pendientes del dominio (incluidos los datos de seed) y las de Identity, y crea los roles y el administrador inicial.
- Las migraciones están en `SiMaVeh.DataAcces/Migrations` (comandos en [Documentation/Migrations/Migrations.txt](Documentation/Migrations/Migrations.txt)):
  - `dotnet tool run dotnet-ef migrations add <nombre> --project SiMaVeh.DataAcces --startup-project SiMaVeh.Api --context SiMaVehContext -o Migrations`. El proyecto de inicio es necesario porque `SiMaVehContext` recibe su seeder y su configurador por inyección de dependencias.
  - Revertir la última sin aplicar: `dotnet tool run dotnet-ef migrations remove` (mismos parámetros). En Package Manager Console: `Add-Migration`, `Update-Database <anterior>` y `Remove-Migration`.
- Los datos de seed se aplican mediante `HasData`. **Cualquier cambio en los datos de los fixtures requiere una nueva migración.**
- Las migraciones se reiniciaron en la 0.11.0, al pasar a PostgreSQL: hay una inicial por contexto (`InicialPostgreSql`, `InicialIdentidad`).
  - Desde EF Core 9, `MigrateAsync` falla si el modelo difiere del snapshot. `MigracionesTests` lo verifica con `HasPendingModelChanges()`: si falla, falta generar una migración.
- **Secuencias y seed**: PostgreSQL no avanza la secuencia identity al insertar datos de seed con Id fijos.
  - Toda migración que inserte seed en una tabla con Id autogenerado llama al final del `Up` a `migrationBuilder.SincronizarSecuenciaId("<Tabla>")` (`DataAcces/Extensions`), con la tabla raíz en TPT.
  - `MigracionesTests` falla si falta.
- **Fechas**: `ConfiguradorFechas` mapea toda propiedad `DateTime` a `timestamp without time zone` (Npgsql, por defecto, usa `timestamptz` y rechaza las fechas que no son UTC). Comportamiento y comparaciones de texto: ver [specs/08](specs/08-persistencia-y-operacion.md#base-de-datos).

Nota: la carpeta del proyecto DataAccess está mal escrita como `SiMaVeh.DataAcces/`, pero el archivo csproj y el namespace son `SiMaVeh.DataAccess`.

## Arquitectura

Tres proyectos: **Api → DataAccess → Domain** (Api también referencia a Domain directamente).

### Inyección de dependencias
`Program.cs` usa el hosting de `WebApplication.CreateBuilder` (top-level statements) y Lamar reemplaza al contenedor por defecto (`builder.Host.UseLamar(...)`). La configuración de MVC/OData (`Extensions/ServiceCollectionApiExtension.AgregarApi`), la de seguridad (`AgregarSeguridad`) y el pipeline HTTP (`Extensions/ApplicationBuilderExtension.UsarPipelineApi`) son extension methods de composición que comparten `Program` y el host de tests. Cada proyecto tiene un `ServiceRegistry` (`ApiRegistry`, `DataAccessRegistry`, `DomainRegistry`) y cada uno usa `Scan(... WithDefaultConventions())`, de modo que `IFoo` → `Foo` se resuelve automáticamente. Además, varias familias de tipos se descubren por escaneo y no requieren registro manual: los validadores (`AddValidatorsFromAssemblyContaining` en DomainRegistry), los `IEnumParser<T>`, los seeders (`IAplicadorSeed`) y los configuradores del contexto (`IConfiguradorContext`). `IRepository<,>` está registrado como genérico abierto en DataAccessRegistry. Solo hay que registrar explícitamente lo que no encaje en ninguno de estos mecanismos.

**Diseño de clases**: priorizar clases inyectables (con interfaz en `Interfaces/`) sobre miembros `static`. Los `static` se reservan para constantes, extension methods de composición y helpers privados puros. Ver el skill `diseno-clases-csharp`.

## Skills

Los skills del repositorio viven en `.agents/skills/<nombre>/SKILL.md`, compartidos con cualquier agente. En `.claude/skills/<nombre>/SKILL.md` hay solo un puntero con el mismo frontmatter, para que Claude Code los descubra. Se editan en `.agents/`.

| Skill | Cuándo |
| --- | --- |
| `diseno-clases-csharp` | Al crear, modificar o revisar clases, servicios, helpers, validaciones, opciones o controllers C#: inyectables vs `static`, options pattern, un tipo por archivo, constantes, tests. |
| `publicar-version` | Solo a pedido del usuario: pasar a `main` la versión lista en `develop` y crear su tag, en `simaveh`, `simaveh-ui` y `simaveh-e2e`. |
| `find-skills` (terceros) | Para buscar e instalar skills nuevos. |
| `grill-me` (terceros) | Solo a pedido del usuario: entrevista para afinar un plan o un diseño. |

**Skills de terceros**: se instalan con `npx skills` y quedan registrados (origen y commit) en `skills-lock.json`. El instalador crea `.claude/skills/<nombre>` como junction con ruta absoluta hacia `.agents/skills/<nombre>`. Git no las reconoce como enlaces (`core.symlinks=false`) y las trata como carpetas, así que se commitearía todo el contenido duplicado; además, la ruta absoluta se rompe en otro clon. **Después de instalar o actualizar**, reemplazar la junction por el puntero: borrarla con `cmd /c rmdir .claude\skills\<nombre>` (sin `/s`, para no tocar `.agents`) y crear `.claude/skills/<nombre>/SKILL.md` con el mismo frontmatter que el de `.agents` y el texto de puntero. Ver `grill-me` como ejemplo. Los skills de terceros no se editan a mano.

### Domain (`SiMaVeh.Domain`)
- Todas las entidades derivan de `DomainMember<TId>` (mayormente `long`; `Moneda`, `UbicacionPieza` y `EquipamientoAirbags` usan claves `string`). Todas las propiedades son `virtual` porque están habilitados los proxies de lazy loading de EF.
- Las relaciones bidireccionales se mantienen consistentes dentro de las propias entidades mediante `IEntityChanger<...>.Cambiar(...)` e `ICollectionManager<...>.Agregar/Quitar(...)`. Cada lado actualiza al otro; por ejemplo, `Provincia.Cambiar(pais)` quita la provincia del Pais anterior y la agrega al nuevo. Usar estos métodos en lugar de asignar las propiedades de navegación directamente. Los setters de navegación siguen siendo públicos porque OData los necesita.
- La igualdad es por identidad y está implementada solo en `DomainMember`: dos entidades son iguales si son del mismo tipo (ignorando el proxy de EF) y tienen el mismo Id asignado. Una entidad transitoria (sin Id) solo es igual a sí misma. El hash se calcula una vez y se conserva. No sobrescribir `Equals`/`GetHashCode` en las entidades; los duplicados por atributos (por ejemplo, el mismo nombre) se validan aparte. Las colecciones son `ISet<>`.
- Los validadores de FluentValidation están en `Validators/Validador<Entidad>.cs`, se registran solos por escaneo del ensamblado y los ejecuta el filtro global `Utils/FiltroValidacion` de la API sobre el cuerpo de cada pedido (los errores aparecen en `ModelState`). No volver a `FluentValidation.AspNetCore`: está en desuso y no admite FluentValidation 12.
- `EntityTypeGetter` mapea cada nombre de tipo a su nombre de entity set de OData (constantes en `Constants/EntitySet`). Lo usan el constructor del modelo EDM y los controllers para comparar valores de `navigationProperty`.
- `DataSeed/` contiene los datos de los fixtures (geografía, marcas, monedas, modelos, repuestos, etc.). La cadena es: `Constants/<X>` (nombres) → `Fixtures/<X>/FixtureGetters/*FixtureGetter` (construye objetos `DatosEntidad` con IDs fijos, a veces separados por país como `Argentina/` o `Uruguay/`) → `*FixtureGettersProvider` → `Fixture<X>`.
  - Los nombres que se usan una sola vez (modelos, localidades de CABA y Uruguay) van en el getter, sin constante.
  - **Modelos**: un getter por marca en `Fixtures/GrupoModelo/FixtureGetters/Marcas`, con `Grupo(id, nombre, (id, cilindrada, Motorizacion), ...)`. La base arma la `Version`.
  - **Recomendaciones por modelo**: las calcula `Recomendaciones/RecomendadorMotorizacion` según la `Motorizacion`, que no es una propiedad del dominio. Lo usan los seeders de `ModelosVehiculo` y de sus dos tablas intermedias.
  - **Ids explícitos y estables**: agregar al final, sin renumerar. Piezas, aceites y fluidos comparten numeración (TPT), igual que repuestos y kits.

### DataAccess (`SiMaVeh.DataAcces`)
- `SiMaVehContext.OnModelCreating` delega en `IConfiguradorSiMaVehContext`, que aplica todos los `IConfiguradorContext` registrados (en `Model/ConfiguradoresContext`: IDs autogenerados, jerarquía TPT, relaciones many-to-many, fechas, filtros de propiedad), y en `IDataSeeder`. Para agregar una configuración alcanza con crear una clase que implemente `IConfiguradorContext`. `IConfiguradorSiMaVehContext` no hereda de `IConfiguradorContext` a propósito: si lo hiciera, el escaneo lo incluiría en su propia lista.
- **Borrado restringido**: `SiMaVehContext.ConfigureConventions` agrega `Model/Convenciones/ConvencionBorradoRestringido`, una convención de finalización que pasa las relaciones 1:N de `ClientSetNull` a `ClientNoAction`. EF nunca les pone nulo a los dependientes cargados al borrar, y el esquema no cambia (las claves foráneas siguen en `NO ACTION`). Una relación nueva queda restringida sola. Antes de borrar, `GenericController.Delete` consulta `Model/VerificadorBorrado` (API), que recorre las claves foráneas del modelo de EF hacia el tipo y sus ancestros (sin las de cascada, que son N:M y TPT) y, para un Usuario, las cuentas vinculadas. Si encuentra algo, responde 409 con `MensajesApi.BorradoConRelaciones` y los nombres de `Constants/NombresEntidades`. El respaldo es el 409 genérico del middleware.
- Las entidades intermedias de las relaciones many-to-many están en `Model/Relations` (por ejemplo `MarcaCategoriaMarca`).
- `DataSeed/Seeders/<X>Seeder` hereda de `SeederBase<TEntidad>` e implementa `GetSeeds()`, que convierte los fixtures de Domain en objetos anónimos. La base los aplica con `HasData`, y `DataSeeder` ejecuta todos los seeders descubiertos. Para agregar una entidad con seed: agregar el fixture en Domain, crear el seeder y generar una migración.
- `IRepository<TBe, TBeId>` / `Repository<TBe, TBeId>` es un repositorio genérico de EF con un contrato mínimo (sin tipos de EF expuestos). Se inyecta por constructor.
- **Reglas al guardar**: `SiMaVehContext` sobrescribe `SaveChanges` / `SaveChangesAsync` y antes llama a `ISincronizadorKilometraje` (`Model/SincronizadorKilometraje`). Este lleva el kilometraje de cada `ServicioReparador` agregado o modificado a su vehículo, con `Vehiculo.RegistrarKilometraje` (solo sube). Como todas las escrituras (repositorio, altas desde el padre, PATCH, `$ref`) terminan ahí, la regla no se repite en los controllers. Sus tests están en `SincronizadorKilometrajeTests` (DataAccess) y `KilometrajeServicioTests` (Api). Después llama a `IVerificadorUnicidad` (`Model/VerificadorUnicidad`): para las altas y ediciones pendientes, busca en la base (sin filtros de propiedad y sin distinguir mayúsculas) los datos que no se repiten, según su tabla `Reglas` (tipo, propiedad y navegación al padre que define el alcance). Si encuentra alguno, lanza `ExcepcionDatosDuplicados` (deriva de `ExcepcionCambioRechazado`), que el middleware responde como 400 con los mensajes. Un dato único nuevo se agrega como una fila de `Reglas` (y `DatosInicialesTests` verifica que el seed la cumpla). Las combinaciones de relaciones que no se repiten (periodicidades) van en `ReglasRelaciones` (`ReglaUnicidadRelaciones`: navegaciones y una condición booleana opcional) y se controlan solo cuando todas sus relaciones están asignadas.
- `RelatedEntityAdder/Changer/Remover` dan soporte a las operaciones `$ref` de OData y delegan en `OperadorEntidadesRelacionadas`, que implementa una sola vez el algoritmo: buscar el destino, buscar la entidad relacionada, aplicar la acción, correr el control opcional `antesDeGuardar` y guardar. Cuando una entidad tiene más de una navegación al mismo tipo, se usa el overload de `TryChangeRelatedEntityAsync` que recibe la acción de cambio. Por ejemplo, TipoCambio usa `(tc, m) => tc.CambiarMonedaOrigen(m)`.

### Api (`SiMaVeh.Api`)
- Prefijo de ruta OData: `simaveh` (`UriConstants.PrefijoRutaOData`). El modelo EDM se construye en `Model/SiMaVehODataModelBuilder.cs`, una sola vez en `Program`, y se registra como singleton `IEdmModel` (`AgregarApi`) (lo usa `UriParser`). **Cada entidad nueva que se exponga necesita su línea `Registrar<TBe, TBeId>(builder)` allí** (con `conExpand: false` si no tiene navegaciones), y las clases base abstractas (`Vehiculo`, `Persona`, `Recambio`, `TargetMantenimiento`) se declaran con `RegistrarAbstracta<T>`: sin entity set, pero con las mismas opciones de consulta, porque OData valida `$top`/`$count` de una navegación de colección con su tipo declarado (sin ellas, `Usuarios(k)/Vehiculos?$top=10` responde 400). Los comentarios de ese archivo explican el conflicto conocido entre `$expand` y `PageSize`.
- `Controllers/GenericController<TBe, TBeId>` provee Get, Get(key), Post, Put, Patch, Delete y métodos `DeleteRef` sin implementar (501). `Patch` y `Put` validan la entidad resultante con `IValidadorEntidades` (`Utils/`; `FiltroValidacion` solo ve el cuerpo o el `Delta`), y `Patch` rechaza cambios del `Id`. El `Put` usa `IRepository.ReemplazarValoresAsync` (reemplaza sin guardar), asigna los enlaces, valida y recién entonces guarda.
- `ValidarSegunTipoAsync` busca el validador del tipo real (`ProxiesEF.TipoReal`, en Domain): Lamar resuelve `IValidator<T>` por contravarianza, y con el tipo del proxy de EF devolvía el de un tipo base.
- **El `$ref` de una relación simple también valida la entidad resultante**: `ODataRelatedEntityChanger` pasa como `antesDeGuardar` una validación con `IValidadorEntidades.ValidarSegunTipoAsync` (el validador del tipo real, sin el proxy: el `$ref` conoce la entidad por su tipo base) y, si hay errores, lanza `ExcepcionCambioRechazado` (400 del middleware). Así se controlan las reglas que dependen de una relación (DNI según el tipo de documento, monedas distintas, periodicidad por defecto sin modelo): en el validador, con la relación opcional (`Must` o `When`, que valen cuando la relación todavía no está).
- **Textos recortados**: `Model/DeserializadorCuerpos` recorta cada texto del cuerpo al leerlo (y pasa a mayúsculas las propiedades de `EnMayusculas`: patente, CPA y código de moneda), así que los validadores y el control de duplicados ven el valor limpio. Los formatos se validan con `Matches(...).WithMessage(...)` en el validador, con el patrón y el mensaje en constantes públicas, y el contrato los publica como `pattern` con `x-simaveh-mensaje-patron`.
- **Relaciones en el cuerpo, solo como enlaces** (altas y ediciones atómicas): `Model/DeserializadorCuerpos` (registrado en `AgregarApi`, en los servicios de la ruta OData) no consulta la base: guarda cada `Navegacion@odata.bind` de una relación simple como `EnlaceCuerpo` en `HttpContext.Items` (`AplicadorEnlaces.ClaveEnlaces`), y responde 400 si el cuerpo trae una entidad anidada (`MensajesApi.RelacionEnCuerpo`) o una colección, anidada o como enlaces (`ColeccionEnCuerpo`). En la acción, `GenericController.AsignarEnlacesYValidarAsync` (Post, Put, Patch y `CrearDesdePadreAsync`, antes de vincular el padre de la ruta) llama a `IAplicadorEnlaces` (`Model/AplicadorEnlaces`, scoped), que por cada enlace: parsea la URL con `IUriParser.TryParsearEnlace`, exige `IVerificadorPropiedad.PuedeReferenciarPersona` si apunta a `Persona`/`Usuario`, busca la relacionada con `IGenericEntityGetter` (con los filtros de propiedad: lo ajeno no existe) y la asigna con `IResolutorRelaciones`. Después se valida la entidad resultante y se guarda todo junto; si algo falla, 400 sin guardar (`EnlaceCuerpoInvalido`, `EnlaceCuerpoInexistente`).
- `IResolutorRelaciones` (`Model/ResolutorRelaciones`, singleton con caché) traduce `(tipo, navegación)` al método del dominio que la asigna: `Cambiar{Navegacion}(Rel)` si existe (TipoCambio: `CambiarMonedaOrigen`), o `IEntityChanger<Rel,...>.Cambiar` si es la única navegación de ese tipo. `EnlacesCuerpoTests` verifica que resuelva todas las navegaciones simples del EDM, que son las del `PUT $ref` y las que publica el contrato: una navegación simple nueva necesita su método de relación.
- Los enlaces de `$ref` se leen con `IUriParser.TryParsearEnlace<TRelacionada, TClave>`, que exige la forma `Set(clave)` y un entity set del tipo de la navegación (o derivado). Si el enlace no es válido, `ODataRelatedEntityAdder/Changer` devuelven 400, y `ResultFromHttpStatusCode` lo responde con `MensajesApi.EnlaceInvalido`. Los controllers concretos (`<Plural>Controller`, con el nombre del entity set) reciben `(IControllerParameter parameters, IRepository<TBe, TBeId> repository)`, heredan de él y agregan getters de propiedades (`GetNombre`, `GetPais`, `GetPartidos`, ...), implementados con `ObtenerPropiedad(key, entity => entity.X)`, y `CreateRef`/`DeleteRef`. En estos, `navigationProperty` se compara con los nombres de `entityTypeGetter` y el trabajo se delega en `IODataRelatedEntityAdder/Changer/Remover`, que parsean la URI del `$ref` (`Utils/UriParser`). [ProvinciasController.cs](SiMaVeh.Api/Controllers/ProvinciasController.cs) es el ejemplo de referencia.
- Las dependencias de los controllers vienen agrupadas en un único `IControllerParameter` (`Controllers/Parametrization`).
- Los errores los maneja un middleware de excepciones propio (`ErrorManagement/Middlewares`, primero en `UsarPipelineApi`), que responde 500 con una lista JSON (mensajes en `Constants/MensajesApi`), 400 con los mensajes de una `ExcepcionCambioRechazado` (datos repetidos o `$ref` inválido para el dominio), o 409 si la base rechaza el cambio por una clave foránea (por ejemplo, al borrar un registro referenciado), y `ErrorsBuilder` da formato a los errores de `ModelState`. **Todo error con cuerpo es una lista JSON de mensajes** (`["mensaje", ...]`, `ErrorManagement/ResultadoErrores`), también en las rutas OData: el filtro global `ErrorManagement/FiltroFormatoErrores` convierte cualquier 400 (el `BadRequest(lista)` de una acción, que el formateador de OData envolvería en `{ "value": [...] }`; el error de una opción de consulta inválida de `[EnableQuery]`, del que deja solo el mensaje, sin stack trace; un 400 sin cuerpo), y el middleware usa el mismo `ResultadoErrores`. Un 400 nuevo se responde con `BadRequest(new[] { mensaje })`; no hace falta construir el formato a mano.
- El logging usa NLog 6 (`nlog.config`). Los archivos rotan por día: `archiveSuffixFormat` arma el nombre del archivado (`archiveNumbering` y `{#}` son de NLog 5). La carpeta sale de `Logs:Carpeta` con `${configsetting}` (la variable `carpetaLogs`), y si falta, `${basedir:dir=logs}`. `OperacionTests` carga el `nlog.config` real y verifica las dos rutas.
- **Operación** (`Operacion/`, registrada en `Extensions/ServiceCollectionOperacionExtension.AgregarOperacion`, que comparten `Program` y `HostDePrueba`): opciones `Cors` (`OpcionesCors`, `ConfiguradorCors`: política por defecto) y `Proxy` (`OpcionesProxy`, `ConfiguradorEncabezadosReenviados`: `KnownProxies` y `KnownIPNetworks`, sin límite de saltos), validadas al iniciar. `UsarPipelineApi` usa `UseForwardedHeaders` (primero) y `UseCors` (después del ruteo, antes del limitador y de la autenticación, para que el preflight se responda sin sesión) solo si están configurados. `UsarPipelineApi(redirigirHttps: true)` lo llama `Program`; el host de pruebas no redirige. Para simular la IP de la conexión en un test: `host.GetTestServer().SendAsync(c => c.Connection.RemoteIpAddress = ...)`.

### Contrato de la API (OpenAPI)
- `GET /openapi.json` y `GET /openapi.yaml` (`ContratoController`, fuera del prefijo OData) publican el contrato OpenAPI 3.0; Swagger UI está en `/swagger`. El CSDL de OData sigue en `GET /simaveh/$metadata`.
- Lo genera `Contrato/GeneradorContratoOpenApi`, registrado como singleton en `ApiRegistry`. **Los paths salen de las rutas que el router de OData realmente registra** (`IActionDescriptorCollectionProvider`), así que el contrato se actualiza solo al agregar o quitar acciones en los controllers. Los esquemas y los parámetros de consulta vienen de la conversión del modelo EDM (`Microsoft.OpenApi.OData`). Si esa conversión ya describe una ruta registrada, se reutiliza su operación; si no (PUT, getters de propiedades, `$ref`, `$metadata`), la operación se arma desde el EDM.
- Exclusiones intencionales: la forma duplicada con la clave como segmento (`/Provincias/{key}`), los `DeleteRef` heredados de `GenericController` (siempre responden 501) y los `$ref` sobre entidades sin navegaciones del tipo que corresponde (POST y DELETE usan navegaciones de colección; PUT, navegaciones simples). Además, `$search` no se anuncia (no está habilitado), `$expand` solo donde el modelo lo permite, y las opciones de consulta solo en acciones con `[EnableQuery]`.
- Si aparece una forma de ruta que el generador no sabe describir, lanza `NotSupportedException` y fallan los tests de `ContratoTests`. Esos tests también verifican que cada operación del contrato tenga una ruta registrada y viceversa.
- Versiones: `Microsoft.OpenApi` y `Microsoft.OpenApi.OData` 2.x son la línea alineada con .NET 10; la 3.x va con ASP.NET Core 11. `Microsoft.OData.Core` está fijado en la versión que exige `Microsoft.AspNetCore.OData` (8.4.4 para la 9.5.0).
- En la 2.x de `Microsoft.OpenApi` las colecciones de los modelos no vienen inicializadas, y las referencias se resuelven contra los componentes registrados del documento (`RegisterComponents` y `SetReferenceHostDocument`, al final de `Generar`).
- **Cuerpos de escritura**: `GeneradorContratoOpenApi.AgregarEsquemasEscritura` crea `<Entidad>Escritura` (`allOf` de la entidad y un `"<Navegacion>@odata.bind"` string/uri por cada navegación simple, incluidas las heredadas) para las entidades concretas con navegaciones simples, y `Ajustar` lo usa como cuerpo de POST, PUT, PATCH y altas desde el padre (`UsarEsquemaEscritura`).
- **Reglas de validación**: `Contrato/DescriptorReglasValidacion` (singleton en `ApiRegistry`) lee las reglas de cada `IValidator<T>` (FluentValidation) y las vuelca en el esquema del tipo: `NotNull` quita el `nullable`, `NotEqual("")` agrega `minLength: 1`, las comparaciones con un valor dan `minimum`/`maximum` (exclusivos si son estrictas), los largos dan `maxLength`/`minLength`. Las comparaciones con otra propiedad van en `x-simaveh-comparaciones` y la regla `AlMenosUno` (`SiMaVeh.Domain/Validators/Reglas`), en `x-simaveh-al-menos-uno` (`Constants/ExtensionesContrato`). Cada esquema recibe solo las reglas de las propiedades que declara (las heredadas van en el del tipo base), y se ignoran los `Include`, las reglas con `When`/`Unless` y los `Must`. **Una regla nueva que el front deba conocer tiene que ser declarativa**: sin condición y de un tipo que el descriptor traduzca (si no, agregar su traducción). `ContratoTests` (región "Reglas de validacion") cubre cada tipo.
- **Tamaño de página**: las acciones con `[EnableQuery(PageSize = ODataQueryConstants.PageSize)]` publican ese máximo en la extensión `x-simaveh-tamanio-pagina` de su operación (`TamanioPagina` en `GeneradorContratoOpenApi.Ajustar`). El front toma de ahí las filas por página: no cambiar el límite sin regenerar el cliente del front.
- `simaveh-ui` genera su cliente desde este contrato. Al actualizar estos paquetes, comparar el contrato antes y después. El generador ya corrige dos diferencias de la conversión: los cuerpos opcionales y la forma de las navegaciones opcionales (`DescribirNavegacionesOpcionales`).

### Seguridad (autenticación y roles)
- **Cuentas**: ASP.NET Identity con `Cuenta : IdentityUser<long>` (`DataAcces/Model/Identidad`), que tiene `UsuarioId` (vínculo opcional y único con el `Usuario` del dominio) y `DebeCambiarPassword`. Usa su propio contexto, `SiMaVehIdentidadContext`, contra la misma base, con migraciones en `SiMaVeh.DataAcces/MigrationsIdentidad` y tabla de historial `__EFMigrationsHistoryIdentidad`. No toca el snapshot del dominio. Para crear una migración de Identity:
  `dotnet tool run dotnet-ef migrations add <nombre> --project SiMaVeh.DataAcces --startup-project SiMaVeh.Api --context SiMaVehIdentidadContext -o MigrationsIdentidad`
  `dotnet-ef` es una herramienta local (`dotnet-tools.json`, se instala con `dotnet tool restore`). `SiMaVeh.Api` referencia `Microsoft.EntityFrameworkCore.Design` (solo en diseño) para que funcione.
- **Roles**: `Administrador` y `Usuario` (`Api/Constants/Roles`). Al iniciar, `InicializadorIdentidad` (lo invoca `InicializadorBaseDatos`) crea los roles y, si no hay ningún administrador, la cuenta **`admin` / `admin`**. Esa cuenta se crea sin pasar por la política de contraseñas, queda con `DebeCambiarPassword` y deja un warning en el log mientras conserve esa contraseña. Se puede cambiar con `AdministradorInicial:Usuario/Password`.
- **Política de contraseñas** para el resto de las cuentas: al menos 8 caracteres, con un número y una minúscula. Bloqueo de 5 minutos tras 5 intentos fallidos. Los mensajes de Identity están en español (`DescriptorErroresIdentidad`).
- **Límite de intentos de login por IP**: rate limiter de ASP.NET Core con la política `PoliticaLimiteLogin` (`IRateLimiterPolicy`, ventana fija), aplicada con `[EnableRateLimiting]` solo en `AuthController.Login`. Opciones en `LimiteLogin:Intentos` / `:VentanaSegundos` (`OpcionesLimiteLogin`, 10 por 60 s), validadas al iniciar (`ValidadorOpcionesLimiteLogin`). Al superarlo, 429 con `Retry-After`. `UseRateLimiter` va después de `UseRouting`.
- **JWT**: `POST /auth/login` emite el token (`GeneradorToken`). El token lleva los claims `sub`, `name`, `email`, `role` y `sello` (el security stamp de la cuenta), más `usuario_id` cuando la cuenta está vinculada (nombres en `Constants/ClaimsSeguridad`). Configuración en `Jwt:Emisor`, `Jwt:Audiencia`, `Jwt:MinutosExpiracion` (30, el token de acceso), `Jwt:DiasRefresco` (7, el de refresco) y `Jwt:Clave` (`OpcionesJwt`):
  - `Jwt:Clave` es secreta y tiene que tener al menos 32 caracteres: fuera de desarrollo va en una variable de entorno (`Jwt__Clave`), nunca en `appsettings`. En desarrollo se puede usar user-secrets (`dotnet user-secrets set Jwt:Clave "<clave>" --project SiMaVeh.Api`).
  - `ValidadorOpcionesJwt` la valida **al iniciar** (`ValidateOnStart`): sin clave, o con una clave corta, la API no arranca. En Development, si falta, `ConfiguradorOpcionesJwt` genera una efímera (los tokens dejan de valer al reiniciar).
  - La validación del token la configura `ConfiguradorJwtBearer`, con la clave de `IProveedorClaveFirma`, la misma que usa el generador.
- **Vigencia de la sesión (security stamp)**:
  - Después de validar firma y vencimiento, `EventosJwtBearer` consulta `IValidadorSesion`, que compara el `sello` del token con el security stamp de la cuenta. El stamp vigente queda en `IMemoryCache` unos 30 segundos.
  - Si la cuenta se borró, se bloqueó, cambió de rol o de persona vinculada, o le cambiaron la contraseña, el stamp cambió y el token deja de valer **al instante**: `ServicioCuentas` y `ServicioSesion` invalidan la caché. Cambiar solo el email no corta la sesión.
  - `POST /auth/cambiar-password` responde 200 con un **token nuevo** (`RespuestaLogin`), porque el cambio invalida el anterior.
- **Refresh token rotativo**: `IServicioRefresco` (`Seguridad/ServicioRefresco`) emite, canjea y revoca los tokens de refresco. Guarda solo el hash SHA-256 en `SiMaVehIdentidadContext.SesionesRefresco` (`SesionRefresco`: cuenta, `Familia` = la cadena de una sesión, sello de la cuenta, vencimiento, reemplazo y revocación). Canjear marca `ReemplazadaEn` (token de concurrencia: de dos canjes simultáneos prospera uno) y emite el siguiente de la familia con el plazo completo. Reusar uno ya canjeado revoca la familia, salvo dentro de `GraciaReuso` (30 s). Si cambió el security stamp, la cuenta está bloqueada o no existe, también revoca. Las horas se truncan a microsegundos (la precisión de PostgreSQL) para que el token de concurrencia compare igual. Los tests usan un `TimeProvider` propio (`RefrescoTests`).
- **Servicios**: la lógica está en `IServicioSesion` (login, refresco, cierre de sesión, cuenta actual, cambio de contraseña) e `IServicioCuentas` (administración y sus reglas), que devuelven `ResultadoOperacion` / `ResultadoOperacion<T>` (`Utils/`).
  - Los controllers (`AuthController`, `CuentasController`) heredan de `ControllerConResultados` y solo traducen ese resultado a HTTP.
  - `ICuentaActual` da la cuenta del pedido según los claims.
  - Modificar una cuenta (datos, roles y stamp) es **atómico**: va en una transacción del `SiMaVehIdentidadContext`, envuelta en `CreateExecutionStrategy().ExecuteAsync`, como exige `EnableRetryOnFailure`.
- **Registro**: `Extensions/ServiceCollectionSeguridadExtension.AgregarSeguridad` (Identity, JWT, opciones, servicios) y `Extensions/MvcOptionsSeguridadExtension.AgregarFiltrosSeguridad`. Los servicios de seguridad se registran ahí explícitamente, en un solo lugar que comparten `Program` y el host de tests.
- **Endpoints** (fuera del prefijo OData; rutas en `UriConstants.Auth*`, mensajes en `Constants/MensajesSeguridad`):
  - `POST /auth/login`, `POST /auth/refrescar` y `POST /auth/cerrar-sesion` (anónimos), `GET /auth/me` y `POST /auth/cambiar-password`.
  - `/auth/cuentas` (solo Administrador): listar, crear, modificar (rol, bloqueo, email, Usuario vinculado), restablecer contraseña y borrar. No permite borrar la cuenta propia ni dejar el sistema sin administradores activos.
  - Los errores se devuelven como lista de mensajes (400), igual que la validación de entidades.
- **Autorización**:
  - La política por defecto (fallback) exige una cuenta autenticada en todo, `$metadata` incluido.
  - Solo son anónimos (`[AllowAnonymous]`) el login, el refresco y el cierre de sesión, `/version` y el contrato (`/openapi.*`, Swagger UI).
  - La **matriz de acceso** está en `Seguridad/PoliticaAccesoEntidades` y distingue la operación (`OperacionEntidad`): **Alta** (POST /Set), **AltaDesdePadre** (POST /Padre(k)/Navegacion), **Modificacion** (PUT/PATCH y cualquier `$ref`) y **Baja** (DELETE). Lectura: cualquier cuenta. La tabla completa está en el comentario de la clase. En resumen, el rol Usuario:
    - crea `Automoviles`;
    - crea desde el padre `Automoviles(k)/ServiciosReparadores`, `ServiciosReparadores(k)/Mantenimientos` y `Usuarios(k)/Telefonos`;
    - modifica `Automoviles`, `ServiciosReparadores`, `Mantenimientos`, `Telefonos` y `Usuarios`;
    - borra todo eso menos `Usuarios`.
    Lo demás, y cualquier combinación que no figure, solo Administrador. `EquipamientosAirbags` y `UbicacionesPieza` (catálogos calculados) son de solo lectura: ningún rol escribe (lista vacía, 403).
  - La matriz la aplica el filtro global `FiltroAccesoEntidades`, que clasifica la operación por la **ruta OData** del pedido (segmentos y verbo); no hace falta decorar los controllers. Los pedidos que no son OData no pasan por el filtro.
- **Propiedad (cada Usuario ve y escribe solo lo suyo)**:
  - **Filtros globales de EF Core**, en `DataAcces/Model/ConfiguradoresContext/ConfiguradorFiltrosPropiedad`, sobre la raíz de cada jerarquía: `Vehiculo` (dueño `Usuario`), `ServicioReparador` (`Vehiculo.Usuario`), `Mantenimiento` (`ServicioReparador.Vehiculo.Usuario`) y `Telefono` (los de usuarios, solo el propio; los de reparadores son públicos).
    - Cubren listas, `$expand`, navegaciones (lazy loading), búsquedas por clave y `$ref`: lo ajeno no existe (404).
    - El alcance sale de `IAlcanceDatos` (DataAccess), implementado en la Api por `AlcanceDatosCuentaActual`. Sin pedido HTTP o con rol Administrador no hay restricción; con rol Usuario, se ven los datos del `usuario_id` de la cuenta, o nada si no está vinculada.
    - `SiMaVehContext` expone `AlcanceSinRestriccion` / `AlcanceUsuarioId` y pasa `this` al configurador: **los filtros tienen que referenciar el contexto como `SiMaVehContext`**, así EF los evalúa por consulta. Con una interfaz quedarían fijados al primer contexto.
    - DataAccess no tiene implementación por defecto de `IAlcanceDatos`, a propósito: si falta el registro, falla, en lugar de mostrar todo. Los tests registran `AlcanceDatosDePrueba`.
  - **Búsqueda por clave con consulta**: `Repository.FindAsync` y `GenericEntityGetter` usan `BuscarPorClaveAsync` (`DataAcces/Extensions`) en lugar de `DbSet.FindAsync`, que devuelve entidades ya trackeadas sin aplicar los filtros.
  - **`Persona` no tiene filtro**: `p is Usuario` no se puede traducir cuando EF lo aplica a una consulta sobre `Reparador`. Las reglas que faltan las aplica `FiltroPropiedadEntidades` (filtro de acción) con `IVerificadorPropiedad`:
    - `Usuarios(k)`: solo el propio. `UsuariosController.Get()` filtra la lista.
    - Escrituras sobre `Telefonos(k)`: solo los propios.
    - `$ref` a `Usuario` / `Persona`: solo hacia el propio Usuario.
    - Agregar un teléfono a un Usuario: solo uno propio.
  - **Altas desde el padre**:
    - `PostToServiciosReparadores` (Automoviles), `PostToMantenimientos` (ServiciosReparadores) y `PostToTelefonos` (Usuarios), por convención de OData (`PostTo{Navegacion}`).
    - Usan `GenericController.CrearDesdePadreAsync`: buscan el padre con los filtros (si es ajeno, 404), validan el hijo y lo crean vinculado en un solo guardado.
    - Un alta suelta de esos hijos por un Usuario no tendría dueño: por eso es solo de Administrador.
  - **Alta de Automóvil por un Usuario**: `IAsignadorPropietario` (invocado desde `AutomovilesController.Post`) lo deja a su nombre; si la cuenta no está vinculada, 400.
  - **Vínculo obligatorio**: una cuenta de rol Usuario tiene que tener `usuarioId` o `nuevoUsuario` (se crea el Usuario del dominio en el mismo paso).
    - Son contextos distintos, así que si la cuenta falla se borra el Usuario recién creado (compensación).
    - `ValidadorVehiculo` ya no exige `ModeloVehiculo` ni `Usuario` al crear (se asignan después, como en el resto de los validadores).
- **Contrato**: esquema `bearer`; cada operación protegida declara `security` y su 401. Las de escritura declaran además un 403 y la extensión `x-simaveh-roles` (`Constants/ExtensionesContrato`), con los roles de la matriz **para esa operación** (incluidas las altas desde el padre, que el generador describe como POST a una navegación de colección). El front deriva sus permisos de esa extensión.
  - `IDescriptorSeguridadContrato` agrega esa seguridad a las operaciones; `IDescriptorContratoAutenticacion` describe a mano las rutas de `/auth`.
  - Los dos son singletons inyectados en `GeneradorContratoOpenApi` y registrados en `ApiRegistry`.
  - `ContratoSeguridadTests` verifica que las rutas descritas coincidan con los controllers.
- **Tests**:
  - `HostDePrueba` replica `Program`: contenedor Lamar con los registries reales (Api, Domain, DataAccess), y las mismas extensiones de composición: seguridad (`AgregarSeguridad`), avisos (`AgregarAvisos`), operación (`AgregarOperacion`), MVC/OData con los filtros y la validación (`AgregarApi`) y el pipeline (`UsarPipelineApi`, con el middleware de excepciones). No redirige a HTTPS. Usa bases EF InMemory propias de cada host, para el dominio y para Identity (en esta, las transacciones se ignoran). Acepta configuración y entorno, para probar la validación al iniciar, y registros que reemplazan servicios reales (parámetro `servicios`, por ejemplo un servicio que falla).
  - `ClienteConAsync([usuarioId], roles)` / `TokenAsync(usuarioId, roles)` crean una **cuenta real** (con el Usuario vinculado que se indique) y devuelven un cliente o un token. Tiene que ser real porque la API rechaza los tokens de cuentas inexistentes.
  - `CrearUsuarioAsync()` y `EnDominioAsync(...)` preparan y verifican datos sin restricción de alcance. `InicializarIdentidadAsync()` reproduce la inicialización.
  - Clases de test:
    - `SeguridadTests`: autenticación, opciones, matriz por operación y filtro.
    - `SesionTests`: security stamp y modificación atómica.
    - `RefrescoTests`: refresh token rotativo (con un `TimeProvider` de prueba).
    - `PropiedadTests`: cada Usuario ve y escribe solo lo suyo, de punta a punta por HTTP.
    - `CuentasTests`: incluye el vínculo obligatorio.
    - `LimiteLoginTests`: límite de intentos de login por IP.
    - `OperacionTests`: CORS, encabezados reenviados de proxies de confianza y carpeta de los logs.
    - `CuerposYValidacionTests`: cuerpos sin entidades anidadas ni colecciones, validación de PATCH y enlaces de `$ref`.
    - `EnlacesCuerpoTests`: altas y ediciones con enlaces en el cuerpo (atomicidad, reglas, propiedad, resolutor).
    - `ErroresTests`: middleware de excepciones.
    - `ContratoSeguridadTests`.
    - En DataAccess, `FiltrosPropiedadTests`.

### Próximos mantenimientos
- `GET /mantenimientos-proximos[?vehiculoId=]` (`ProximosMantenimientosController`, fuera del prefijo OData) calcula en cada pedido qué repuestos de cada vehículo están vencidos, próximos o al día. Reglas en [specs/02-dominio/mantenimiento.md](specs/02-dominio/mantenimiento.md#próximos-mantenimientos).
- Capas:
  - **Domain**: `BusinessLogic/Mantenimientos/CalculadoraProximosMantenimientos` (`ICalculadoraProximosMantenimientos`), cálculo puro sobre un `Vehiculo` ya cargado, sin EF. Sus tests son `SiMaVeh.Domain.Test/BusinessLogic/CalculadoraProximosMantenimientosTests`.
  - **DataAccess**: `Consultas/ConsultaVehiculosParaAvisos` carga los vehículos con `Include` explícitos y `AsSplitQuery` (modelo → repuestos recomendados, servicios → mantenimientos → recambio, kits → repuestos, periodicidades y targets). Los filtros de propiedad aplican como en el resto.
  - **Api**: `Avisos/ServicioProximosMantenimientos` arma los `ProximoMantenimientoDto` (estado como texto, fechas como `DateOnly`) y los ordena; la fecha de hoy sale de `TimeProvider` (hora local). Las opciones `AvisosMantenimiento` (`OpcionesAvisosMantenimiento`, validadas al iniciar) se registran en `Extensions/ServiceCollectionAvisosExtension.AgregarAvisos`, que comparten `Program` y `HostDePrueba`.
  - **Contrato**: `Contrato/DescriptorContratoProximosMantenimientos` describe la ruta a mano, como `/auth`. `ContratoSeguridadTests` verifica que coincida con el controller.
- Si se agrega un dato al DTO, actualizar el descriptor del contrato, la spec ([specs/04-api-odata.md](specs/04-api-odata.md#próximos-mantenimientos)) y avisar que el front tiene que regenerar el cliente.

### Agregar una entidad nueva (checklist de punta a punta)
1. Domain: modelo que derive de `DomainMember<TId>`, más los métodos de relación, el validador (se registra solo), una constante en `EntitySet` y una entrada en `EntityTypeGetter`.
2. DataAccess: `DbSet` en `SiMaVehContext`, los cambios necesarios en configuradores o entidades intermedias, el seeder si corresponde (se registra solo), y luego una migración (con `SincronizarSecuenciaId` si tiene seed e Id autogenerado).
3. Api: `Registrar<...>` en `SiMaVehODataModelBuilder` y un controller que herede de `GenericController` y reciba `IControllerParameter` e `IRepository<,>`. Si la entidad tiene una relación 1:N hacia otra, su nombre en plural en `Constants/NombresEntidades` (lo exige `BorradoTests`).
4. Seguridad: si la entidad la escribe también el rol Usuario, agregarla en `PoliticaAccesoEntidades` (por defecto queda solo para Administrador) y en los casos de `SeguridadTests`.
5. Propiedad: si la entidad pertenece a un Usuario (directa o indirectamente), agregar su filtro en `ConfiguradorFiltrosPropiedad`, siguiendo la cadena hasta el Usuario.
   - Si depende de un padre, darla de alta desde él: una acción `PostTo{Navegacion}` en el controller del padre con `CrearDesdePadreAsync`, y su fila en la matriz.
   - Sumar casos en `FiltrosPropiedadTests` y `PropiedadTests`.
6. Specs: documentar la entidad en `specs/02-dominio/` (propiedades, reglas, relaciones), y en `specs/06-roles-y-propiedad.md` si cambia la matriz o la propiedad.
