# 07 - Cuentas

Administración de las cuentas de acceso. **Solo Administrador** (otro rol recibe 403).

## Modelo

Una cuenta tiene:

| Dato | Reglas |
| --- | --- |
| Usuario | Obligatorio, único. Solo letras, números y `-._@+`. No se modifica después del alta. |
| Email | Opcional. No se exige único ni se valida el formato (Identity solo lo valida cuando el email es único). Es informativo: no se usa para iniciar sesión ni para enviar correos. |
| Contraseña | Obligatoria en el alta. Cumple la [política](05-seguridad.md#política-de-contraseñas). |
| Rol | Uno solo: `Administrador` o `Usuario`. Otro valor: 400 "El rol debe ser uno de: Administrador, Usuario." |
| Bloqueada | Una cuenta bloqueada por un administrador no puede iniciar sesión, y sus sesiones abiertas se cortan. En la respuesta, `bloqueada` es verdadero también durante el bloqueo temporal por intentos fallidos. Guardar la cuenta con `bloqueada: false` levanta cualquier bloqueo. |
| Persona vinculada (`usuarioId`) | Id de un `Usuario` del dominio. Una persona solo puede estar vinculada a **una** cuenta. |
| `debeCambiarPassword` | Se marca cuando la contraseña la asigna un administrador (alta o restablecimiento) o es la inicial. Se limpia cuando el titular la cambia. |

## Vínculo con la persona

- Una cuenta de rol **Usuario tiene que estar vinculada** a una persona. Se elige una de dos formas, no ambas:
  - **Existente**: `usuarioId` de un Usuario del dominio que no esté vinculado a otra cuenta.
  - **Nueva**: `nuevoUsuario { nombre, apellido, numeroDocumento }`. La API crea la persona en el mismo paso, con las validaciones del dominio (los tres datos son obligatorios).
- Una cuenta de rol Administrador puede tener o no una persona vinculada.
- Si la cuenta no se puede crear después de haber creado la persona nueva, la persona se borra (**compensación**): no quedan personas huérfanas.
- Las cuentas de rol Usuario creadas antes de esta regla pueden no tener vínculo. Funcionan, pero no ven datos propios. La interfaz les avisa que pidan la vinculación.

Decisión del 2026-12-04 ("vincular al crear"); ver [decisiones](decisiones.md).

## Endpoints

| Endpoint | Descripción | Respuesta |
| --- | --- | --- |
| `GET /auth/cuentas` | Lista todas las cuentas | 200 `CuentaDto[]` |
| `GET /auth/cuentas/{id}` | Una cuenta | 200 / 404 |
| `POST /auth/cuentas` | Alta: `{ usuario, email, password, rol, usuarioId?, nuevoUsuario? }` | 201 `CuentaDto` / 400 |
| `PUT /auth/cuentas/{id}` | Modificación: `{ email, rol, bloqueada, usuarioId?, nuevoUsuario? }` | 200 `CuentaDto` / 400 / 404 |
| `POST /auth/cuentas/{id}/password` | Restablecer contraseña: `{ password }` | 204 / 400 / 404 |
| `DELETE /auth/cuentas/{id}` | Borrar | 204 / 400 / 404 |

`CuentaDto`: `{ id, usuario, email, roles[], usuarioId, bloqueada, debeCambiarPassword }`.

## Reglas

| Regla | Mensaje (400) |
| --- | --- |
| Usuario obligatorio en el alta | "El usuario es obligatorio." |
| Contraseña obligatoria (alta y restablecimiento) | "La contraseña es obligatoria." |
| Rol Usuario sin vínculo | "Una cuenta con rol Usuario tiene que estar vinculada a un Usuario existente o a uno nuevo." |
| Persona existente y nueva a la vez | "Indicar un Usuario existente o uno nuevo, no ambos." |
| La persona indicada no existe | "No existe el Usuario {id}." |
| La persona ya está vinculada a otra cuenta | "El Usuario {id} ya está vinculado a otra cuenta." |
| No puede quedar el sistema sin administradores activos (al quitar el rol, bloquear o borrar al último) | "Tiene que quedar al menos un administrador activo." |
| No se puede borrar la cuenta propia | "No se puede borrar la cuenta propia." |
| Usuario repetido | "Ya existe una cuenta con el usuario '…'." |

Más:

- Un "administrador activo" es una cuenta con rol Administrador y sin bloqueo.
- La modificación es **atómica**: datos, rol y security stamp se guardan juntos o no se guarda nada.
- Restablecer la contraseña:
  - La marca para cambiar (`debeCambiarPassword`).
  - Si la cuenta estaba bloqueada **por intentos fallidos**, la desbloquea. El bloqueo puesto por un administrador se mantiene.
  - Corta las sesiones abiertas.
- Efecto sobre las sesiones de cada cambio: ver [05 - Seguridad](05-seguridad.md#vigencia-de-la-sesión-security-stamp).
