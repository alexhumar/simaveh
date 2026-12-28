# 05 - Seguridad

## Principios

- **Todo requiere sesión**, salvo el login, la renovación y el cierre de sesión (`/auth/refrescar`, `/auth/cerrar-sesion`), `GET /version` y el contrato (`/openapi.*`, `/swagger`). Esto incluye `$metadata` y las lecturas.
- La identidad es una **cuenta de acceso** (usuario + contraseña) con un rol: **Administrador** o **Usuario**. Qué puede hacer cada rol está en [06 - Roles y propiedad](06-roles-y-propiedad.md).
- La sesión es un **token JWT** de acceso, de vida corta, que el cliente manda en cada pedido (`Authorization: Bearer <token>`), y un **token de refresco** con el que la renueva sin volver a pedir la contraseña ([Refresco](#refresco)).
- Cambios sobre la cuenta (bloqueo, borrado, rol, contraseña) **cortan la sesión al instante**, sin esperar al vencimiento del token.

## Endpoints de sesión

| Endpoint | Sesión | Descripción |
| --- | --- | --- |
| `POST /auth/login` | No | Cuerpo `{ "usuario", "password" }`. Responde `RespuestaLogin`. |
| `GET /auth/me` | Sí | Cuenta de la sesión actual (`CuentaDto`). |
| `POST /auth/cambiar-password` | Sí | Cuerpo `{ "passwordActual", "passwordNueva" }`. Responde una `RespuestaLogin` **nueva**. |
| `POST /auth/refrescar` | No | Cuerpo `{ "tokenRefresco" }`. Responde una `RespuestaLogin` **nueva** ([Refresco](#refresco)). |
| `POST /auth/cerrar-sesion` | No | Cuerpo `{ "tokenRefresco" }`. Revoca el token de refresco. Siempre 204. |

```jsonc
// RespuestaLogin
{
  "token": "<jwt>",                              // de acceso
  "expiraEn": "2026-12-04T22:00:00+00:00",
  "tokenRefresco": "<texto aleatorio>",           // se canjea una sola vez
  "tokenRefrescoExpiraEn": "2026-12-11T21:30:00+00:00",
  "cuenta": {
    "id": 1, "usuario": "admin", "email": null,
    "roles": ["Administrador"],
    "usuarioId": null,          // persona (Usuario del dominio) vinculada, si tiene
    "bloqueada": false,
    "debeCambiarPassword": true // la contraseña la asignó un administrador o es la inicial
  }
}
```

### Login

- El login es por **nombre de usuario** (no por email).
- Faltan usuario o contraseña: 400 "Ingresar usuario y contraseña."
- Credenciales incorrectas, cuenta inexistente o bloqueada: siempre el mismo **401** "Usuario o contraseña incorrectos.", para no revelar cuál es el caso.
- **Bloqueo por intentos**: 5 intentos fallidos seguidos bloquean la cuenta 5 minutos.
- **Límite por IP**: como máximo 10 intentos de login por minuto desde la misma dirección IP (ventana fija, configurable con `LimiteLogin:Intentos` y `LimiteLogin:VentanaSegundos`). Al superarlo responde **429** "Demasiados intentos de inicio de sesión. Esperá un momento y volvé a intentar.", con el encabezado `Retry-After`, sin verificar las credenciales. Así nadie puede bloquear una cuenta (por ejemplo, la del administrador) repitiendo intentos fallidos sin límite, ni probar contraseñas contra muchas cuentas. Con una configuración inválida (valores menores o iguales a cero), la API no arranca.
  - Detrás de un proxy inverso, los pedidos llegan con la IP del proxy, así que el límite sería común a todos los clientes. Para evitarlo, el proxy se declara de confianza (`Proxy:Conocidos` o `Proxy:Redes`, ver [08](08-persistencia-y-operacion.md#configuración)): entonces cuenta la IP del cliente que informa `X-Forwarded-For`. Sin proxies configurados, ese encabezado se ignora.

### Cambio de contraseña propia

- Faltan datos: 400 "Ingresar la contraseña actual y la nueva."
- Contraseña actual incorrecta: 400 "La contraseña actual no es correcta."
- La nueva tiene que cumplir la [política](#política-de-contraseñas).
- Al cambiarla, los tokens anteriores (de acceso y de refresco, también los de otras sesiones) **dejan de valer**; la respuesta trae una sesión nueva y la cuenta queda sin la marca `debeCambiarPassword`.

## Token

| Aspecto | Valor |
| --- | --- |
| Algoritmo | HMAC-SHA256 (clave simétrica) |
| Vigencia | 30 minutos, configurable (`Jwt:MinutosExpiracion`). Hasta la 0.20.0, 480 minutos (8 h). |
| Tolerancia de reloj | 1 minuto |
| Emisor / audiencia | `SiMaVeh` (configurables) |
| Claims | `sub` (id de la cuenta), `name` (usuario), `email`, `role`, `sello` (security stamp), `usuario_id` (si la cuenta está vinculada) |

- La **clave de firma** (`Jwt:Clave`, de al menos 32 caracteres) es secreta. Va en una variable de entorno (`Jwt__Clave`), **nunca** en un `appsettings` versionado. En desarrollo también puede ir en user-secrets, que solo se cargan en ese entorno.
  - Sin clave válida, la API **no arranca**.
  - En desarrollo, si falta, se genera una efímera: los tokens dejan de valer al reiniciar.

## Refresco

El token de acceso dura poco (30 minutos). Al vencer, el cliente pide uno nuevo con el **token de refresco**, sin volver a pedir la contraseña: `POST /auth/refrescar` con `{ "tokenRefresco": "..." }` responde una `RespuestaLogin` nueva, con un token de acceso y **otro token de refresco**.

- **Rotativo**: cada token de refresco se canjea **una sola vez**. El presentado deja de valer y el nuevo sigue la misma sesión.
- **Vence a los 7 días sin uso** (`Jwt:DiasRefresco`): cada refresco emite uno nuevo con el plazo completo. Si pasan 7 días sin que el cliente refresque, hay que iniciar sesión de nuevo.
- **Reuso**: presentar un token ya canjeado indica que alguien más lo tenía (o lo tiene). Se responde 401 y se **revoca toda la sesión**: el token que lo reemplazó tampoco vale. Las otras sesiones de la cuenta (otros dispositivos) siguen.
  - **Margen de gracia** de 30 segundos después del canje: dos pestañas que refrescan a la vez, o un reintento después de un corte, reciben 401 sin cortar la sesión.
- **Falla** con 401 "La sesión venció o ya no es válida: iniciá sesión de nuevo." si el token no existe, venció, se revocó o ya se canjeó, o si la cuenta cambió (security stamp: contraseña, rol, persona vinculada, bloqueo o borrado, igual que el token de acceso). Sin token, 400 "Falta el token de refresco.".
- **Cerrar sesión** (`POST /auth/cerrar-sesion`) revoca el token de refresco y los de su sesión. Responde 204 siempre, también con un token desconocido. El token de acceso que ya tenía el cliente sigue valiendo hasta su vencimiento (como mucho 30 minutos): el cliente lo descarta.
- La API guarda solo el **hash** (SHA-256) de cada token de refresco, con la cuenta, la sesión, el vencimiento, el security stamp, quién lo reemplazó y si se revocó (tabla `SesionesRefresco`, en la base de Identity). Al emitir uno nuevo, borra los vencidos de la cuenta.
- `/auth/refrescar` y `/auth/cerrar-sesion` son anónimos: se usan cuando el token de acceso ya venció.

## Vigencia de la sesión (security stamp)

Cada cuenta tiene un *security stamp* que cambia cuando cambia algo sensible. El token lleva el stamp vigente al emitirse (claim `sello`). En cada pedido, la API lo compara con el actual: si no coincide, responde **401**.

| Cambio sobre la cuenta | ¿Corta las sesiones abiertas? |
| --- | --- |
| Bloqueo por un administrador | Sí |
| Borrado | Sí |
| Cambio de rol | Sí |
| Cambio de la persona vinculada | Sí |
| Restablecimiento de la contraseña por un administrador | Sí |
| Cambio de la contraseña propia | Sí, pero la respuesta trae una sesión nueva |
| Cambio de email | No |

El stamp vigente se cachea unos 30 segundos, pero la API invalida esa caché cuando hace el cambio, así que el corte es inmediato. Los tokens de refresco también guardan el stamp: después de esos cambios, la sesión no se puede renovar.

## Política de contraseñas

- Al menos **8 caracteres**.
- Al menos **un número** y **una minúscula**.
- No exige mayúsculas ni símbolos.

Mensajes (en español): "La contraseña debe tener al menos 8 caracteres.", "La contraseña debe tener al menos un número.", "La contraseña debe tener al menos una minúscula."

Nombres de usuario: solo letras, números y `-._@+`, únicos ("Ya existe una cuenta con el usuario '…'."). El email es opcional, no se exige único y no se valida su formato.

## Cuenta inicial

- Al arrancar, si **no hay ningún administrador**, la API crea la cuenta **`admin` / `admin`** con rol Administrador. Se puede configurar con `AdministradorInicial:Usuario` y `AdministradorInicial:Password`.
- Esa contraseña **no** cumple la política a propósito, por practicidad en desarrollo (decisión del 2026-12-02, ver [decisiones](decisiones.md)). Por eso se asigna sin pasar por los validadores.
- Queda marcada con `debeCambiarPassword`, y la API deja un aviso en el log mientras conserve la contraseña inicial.

## Autorización

Se resuelve en dos niveles:

1. **Por rol y operación**: qué roles pueden crear, modificar o borrar en cada entity set (matriz). Si el rol no puede, responde **403**.
2. **Por propiedad**: entre los registros, cuáles son de la cuenta. Lo ajeno responde **404**.

El detalle de los dos niveles está en [06 - Roles y propiedad](06-roles-y-propiedad.md).

## Recomendaciones operativas

- Cambiar la contraseña de `admin` al primer ingreso. La interfaz lo recuerda con un aviso.
- En producción: definir `Jwt:Clave` por variable de entorno y no usar los valores por defecto de `AdministradorInicial`.
- La contraseña de la base no está en `appsettings.json`: fuera de desarrollo se configura por variable de entorno, como la clave JWT ([08](08-persistencia-y-operacion.md#configuración)).
