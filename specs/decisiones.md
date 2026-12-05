# Decisiones

Registro de las decisiones de diseño y de negocio, con su motivo. Las más nuevas van arriba. Cada decisión nueva se agrega acá **con su fecha**, en el mismo cambio que la implementa.

Formato: **fecha — decisión**. Contexto, alternativa elegida y motivo. "Usuario" en el sentido de *quien decide* es el responsable del proyecto.

## 2026-12-05 — Página de inicio en desarrollo

- **Al iniciar en desarrollo se abre Swagger UI (`/swagger`) en lugar de `/simaveh`** (pedido del usuario). Desde la etapa 1 de roles, `/simaveh` exige sesión y el navegador recibía un 401. Swagger UI es anónimo y permite hacer el login y probar la API. Es solo configuración de arranque (`launchSettings.json`, `.vscode/launch.json`); la API no cambia.

## 2026-12-04 — Etapa 2 de roles (API 0.10.0)

- **Cada Usuario ve y gestiona solo lo suyo.** El filtrado se resuelve en la API, con filtros globales por cuenta en EF Core, en lugar de chequeos en cada endpoint. Un solo mecanismo cubre listas, `$expand`, navegaciones, búsquedas por clave y `$ref`.
- **Lo ajeno responde 404, no 403.** Así no se revela que el registro existe.
- **Altas desde el padre** (elegida por el usuario, entre las alternativas "crear desde el padre" y "alta suelta + `$ref`"). Servicios, mantenimientos y teléfonos del rol Usuario se crean con `POST /Padre(k)/Navegacion` y nacen vinculados. Motivo: con un alta suelta, el registro queda sin dueño entre los dos pedidos y su creador no lo vería.
- **El dueño del automóvil lo asigna la API** cuando lo crea un Usuario: no lo elige.
- **Teléfonos de reparadores visibles en solo lectura** para el rol Usuario (decisión del usuario). No ve los teléfonos de otros usuarios.
- **Vínculo obligatorio** de las cuentas de rol Usuario (decisión del usuario: "vincular al crear"). El administrador elige una persona existente o crea una nueva en el mismo paso. Si la cuenta falla, se borra la persona creada (compensación entre contextos).
- **`ValidadorVehiculo` deja de exigir `ModeloVehiculo` y `Usuario`** (decisión del usuario: "comentarlas como las demás"). Exigirlos hacía imposible crear un automóvil, porque las relaciones se asignan después del alta. El dueño igual queda garantizado para el rol Usuario.
- **`Persona` sin filtro en la base**: EF no puede traducir `p is Usuario` en consultas sobre `Reparador`. La regla "un Usuario ve solo su propio Usuario" la aplica la API en el filtro de propiedad.
- **Sin implementación por defecto del alcance de datos** en DataAccess: si falta el registro, la API falla en lugar de mostrar todo.

## 2026-12-02 — Etapa 1 de roles (API 0.9.0 / 0.9.1)

- **ASP.NET Identity + JWT** para autenticación (decisión del usuario). Las cuentas usan un contexto propio en la misma base, sin tocar el modelo del dominio.
- **Dos roles: Administrador y Usuario.**
  - Los catálogos los consulta cualquier cuenta y solo el Administrador los modifica.
  - Las entidades compartidas (talleres, reparadores, geografía, monedas) también son solo del Administrador.
  - La clasificación de entidades la confirmó el usuario.
- **Implementación en dos etapas** (decisión del usuario): primero los permisos por entidad y después el filtrado por dueño.
- **Las cuentas las crea un administrador**: no hay registro abierto.
- **Cuenta inicial `admin` / `admin`** (pedido del usuario: "no es lo más seguro, pero por ahora por fines prácticos"). Se marca para cambiar la contraseña y la API deja un aviso en el log.
- **Login por nombre de usuario**, no por email.
- **Permisos publicados en el contrato** (`x-simaveh-roles`): la API es la única fuente de los permisos y el front los deriva.
- **La sesión se corta al instante** ante bloqueo, borrado, cambio de rol o de contraseña (security stamp en el token), en lugar de esperar al vencimiento.
- **La clave JWT nunca va en `appsettings`**. Se valida al iniciar y, sin ella, la API no arranca (salvo en desarrollo, donde se genera una efímera).
- **Priorizar clases inyectables sobre `static`** (pedido del usuario). Quedó como skill del repositorio: `diseno-clases-csharp`.

## 2026-11-21 — Contrato y calidad (API 0.8.x)

- **Contrato OpenAPI generado en tiempo de ejecución** a partir de las rutas registradas: no puede quedar desactualizado. El front versiona una copia y genera su cliente desde ahí.
- **Igualdad de entidades por identidad** (mismo tipo y mismo Id). Los duplicados por atributos se validan aparte.
- **Correcciones de datos iniciales con migraciones SQL escritas a mano**, para no arrastrar diferencias del snapshot de EF Core 5.
- **SemVer** con la versión en un solo archivo para toda la solución.

## 2019–2020 — Diseño original

- **API OData** sobre ASP.NET Core, con un controller genérico por entidad.
- **Relaciones por `$ref`**: los cuerpos de alta y modificación no llevan relaciones (2019-02-04). Por eso las validaciones de relaciones obligatorias se dejaron comentadas *"hasta poder ingresarlos en un único request"*.
- **Claves calculadas** para `UbicacionPieza` (2019-01-31) y `EquipamientoAirbags`: el Id describe la combinación.
- **Moneda con el código ISO como clave.**
- **Límite de resultados desde el servidor** (2019-01-29): las colecciones paginan de a 25.
- **Setters de navegación públicos** (2020-05-10): OData no funciona con setters protegidos. La consistencia de las relaciones se mantiene con los métodos `Cambiar` / `Agregar` / `Quitar` del dominio.
- **Datos iniciales con fixtures** y migraciones (2020-05): geografía de Argentina y Uruguay, monedas, marcas y catálogos.
