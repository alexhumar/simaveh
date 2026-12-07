---
name: diseno-clases-csharp
description: Convenciones de diseño de clases C# en SiMaVeh. Prioriza clases inyectables (interfaz en Interfaces/, registro por Lamar) sobre miembros static, y define cuándo un static sí corresponde. Usar al crear, modificar o revisar clases, servicios, helpers, validaciones, mapeos, opciones de configuración o controllers C# de este repositorio.
---

# Diseño de clases C# en SiMaVeh

Regla general: **la lógica vive en clases inyectables; `static` queda para lo que no tiene comportamiento reemplazable**.
Ante la duda, inyectable.

## 1. Cuándo una clase inyectable (casi siempre)

Crear una clase con su interfaz cuando la lógica cumpla al menos una de estas condiciones:

- **Dependencias**: usa repositorios, `UserManager`, `DbContext`, `HttpContext` u otros servicios.
- **Estado**: guarda caché, valores calculados una vez o contadores.
- **Entrada/salida**: base de datos, archivos o red.
- **Tiempo**: usa la hora. Inyectar `TimeProvider`; nunca usar `DateTime.Now` ni `DateTimeOffset.UtcNow` directo.
- **Configuración**: depende de opciones o del entorno (`IOptions<T>`, `IHostEnvironment`).
- **Tests**: conviene reemplazarla en tests o probarla aislada.

**Señal de alarma**: un método `static` que recibe un servicio por parámetro (`Metodo(UserManager<Cuenta> um, …)`). Ese método pide a gritos ser un servicio inyectable.

### Cómo

- Interfaz en `<Carpeta>/Interfaces/I<Nombre>.cs`; implementación en `<Carpeta>/<Nombre>.cs`, con constructor primario: `public class ServicioCuentas(UserManager<Cuenta> userManager, …) : IServicioCuentas`.
- **Registro**: Lamar (`WithDefaultConventions` en `ApiRegistry`, `DomainRegistry` y `DataAccessRegistry`) resuelve `IFoo` → `Foo` solo, así que **no hace falta registrarla**. Hay dos excepciones:
  - **Lifetime distinto del default**: los singletons se registran explícitamente en el `*Registry`, por ejemplo `GeneradorContratoOpenApi` y los descriptores que usa. Las dependencias de un singleton también tienen que ser singleton o sin estado por pedido.
  - **Configuración compartida con el host de tests**: `HostDePrueba` usa los mismos registries de Lamar, pero lo que no sale de un registry (la seguridad, MVC/OData, el pipeline) se registra en un extension method de composición que comparten `Program` y `HostDePrueba` (`AgregarSeguridad`, `AgregarApi`, `UsarPipelineApi`). Lo propio de los tests (bases InMemory, por ejemplo) va en el propio `HostDePrueba`.
- Interfaces chicas y por responsabilidad: `IValidadorSesion`, `ICuentaActual`, `IServicioCuentas`. Evitar un "servicio de todo".
- **Controllers delgados**: validan la forma del pedido y traducen el resultado a HTTP. Las reglas de negocio van en servicios que devuelven `ResultadoOperacion` / `ResultadoOperacion<T>` (`Utils/`). La traducción a status code está en `ControllerConResultados`.

## 2. Cuándo `static` sí corresponde

| Caso | Dónde | Ejemplo |
| --- | --- | --- |
| Constantes (`const`) | `Constants/` | `Roles`, `ClaimsSeguridad`, `UriConstants`, `MensajesSeguridad` |
| Extension methods de composición (`IServiceCollection`, `IApplicationBuilder`, `MvcOptions`) | `Extensions/`, uno por tipo extendido | `ServiceCollectionSeguridadExtension.AgregarSeguridad` |
| Extension methods **puros** de consulta sobre `IQueryable` (sin dependencias ni estado) | `Extensions/` del proyecto que los usa | `QueryableClaveExtension.BuscarPorClaveAsync` (DataAccess) |
| Helpers `private static` **puros** dentro de una clase: sin dependencias ni estado, solo transforman sus argumentos | La propia clase | Los que arman esquemas en `DescriptorContratoAutenticacion` |
| Fábricas de un tipo valor o resultado inmutable | El propio tipo | `ResultadoOperacion<T>.Exitosa(valor)` |
| Datos inmutables de solo lectura | Campo `private static readonly` | La matriz `FrozenDictionary` de `PoliticaAccesoEntidades` |

Nunca:

- **Estado estático mutable**, como un `static Lazy<string>` con una clave generada o un diccionario que se modifica. Comparte estado entre hosts y tests; tiene que ser un campo de instancia de un servicio (ver `ConfiguradorOpcionesJwt`).
- **Colecciones públicas mutables**: un `public static readonly string[]` se puede modificar desde afuera. Exponer `IReadOnlyList<T>` (una expresión de colección asignada a `IReadOnlyList<T>` no es casteable a array) o `FrozenDictionary`.
- **Clases `static` con lógica de negocio o con acceso a infraestructura.**

## 3. Configuración: options pattern

- Una clase `Opciones<X>` por sección, con `public const string Seccion` y valores por defecto razonables (`OpcionesJwt`, `OpcionesAdministradorInicial`).
- **Validación como clase** `IValidateOptions<T>`, registrada con `.ValidateOnStart()`: con una configuración inválida la API **no arranca**, en lugar de fallar en el primer pedido (`ValidadorOpcionesJwt`).
- **Valores derivados como clases**:
  - `IPostConfigureOptions<T>` para completar valores, como la clave efímera de desarrollo (`ConfiguradorOpcionesJwt`).
  - `IConfigureNamedOptions<T>` para configurar opciones de terceros a partir de las propias (`ConfiguradorJwtBearer`).
  - No usar lambdas con lógica dentro del extension method de registro.
- Los secretos (claves, contraseñas) nunca van en un `appsettings` versionado: van en variables de entorno (o en user-secrets, que solo se cargan en desarrollo). Única excepción: la credencial fija de la base de desarrollo en `appsettings.Development.json` (ver `specs/decisiones.md`).

## 4. Archivos, nombres y textos

- **Un tipo público por archivo**, records y DTOs incluidos (`Seguridad/Dtos/SolicitudLogin.cs`). La carpeta es el namespace.
- Para un genérico con el mismo nombre que su base, usar un archivo propio con nombre descriptivo (`ResultadoOperacionConValor.cs` contiene `ResultadoOperacion<T>`).
- Identificadores, comentarios y mensajes en español, como el resto del repo.
- **Sin strings mágicos repetidos**: rutas en `UriConstants`, claims en `ClaimsSeguridad`, extensiones del contrato en `ExtensionesContrato` y mensajes para el usuario en `Constants/Mensajes*`. Los usan el código, el contrato y los tests.

## 5. Tests

- **Unitarios**: instanciar la clase con fakes o dobles de sus interfaces. Ejemplos: `UsuariosDePrueba` para `IRepository<Usuario,long>`, `Options.Create(...)` para opciones, y un `TimeProvider` propio (`RelojFijo`) para la hora.
- **HTTP**: `HostDePrueba` replica la configuración de `Program`. Para reemplazar un servicio, registrarlo ahí. Si el servicio es nuevo y lo usa el host, agregarlo también al extension method de composición correspondiente.
- **Si algo cuesta testear**, casi siempre es un `static` o un `new` de una dependencia escondido: convertirlo en inyectable.

## 6. Ejemplos del repo

- **Antes**: `static class ContratoAutenticacion` llamaba a `GeneradorContratoOpenApi.RequiereRoles(...)` (`internal static`).
  **Después**: `IDescriptorContratoAutenticacion` e `IDescriptorSeguridadContrato`, inyectados en `GeneradorContratoOpenApi` y registrados como singleton.
- **Antes**: `static class MapeoCuentas` recibía `UserManager` por parámetro, y las reglas de cuentas estaban en `CuentasController`.
  **Después**: `IServicioCuentas`, con un controller que solo traduce `ResultadoOperacion` a HTTP.
- **Antes**: clave efímera en un `static Lazy<string>` y validación de la clave en un método `static` que corría recién en el primer pedido.
  **Después**: `ConfiguradorOpcionesJwt`, `ValidadorOpcionesJwt` con `ValidateOnStart` e `IProveedorClaveFirma`.

## Checklist

- [ ] ¿Hay un `static` con dependencias, estado, E/S, hora o configuración? → Convertirlo en clase con interfaz.
- [ ] ¿La interfaz está en `Interfaces/` y la implementación tiene constructor primario?
- [ ] ¿El lifetime es el default? Si es singleton, ¿está registrado explícitamente y sus dependencias también lo son?
- [ ] ¿El host de tests necesita el servicio? → Registrarlo en el extension method de composición o en `HostDePrueba`.
- [ ] ¿La configuración se valida al iniciar (`IValidateOptions` + `ValidateOnStart`)?
- [ ] ¿Las colecciones expuestas son de solo lectura?
- [ ] ¿Un tipo público por archivo, sin strings mágicos repetidos?
- [ ] ¿El controller quedó delgado, con la lógica en un servicio testeable?
- [ ] ¿`dotnet build` y `dotnet test` pasan?
