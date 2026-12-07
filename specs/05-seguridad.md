# 05 - Seguridad

## Principios

- **Todo requiere sesión**, salvo el login, `GET /version` y el contrato (`/openapi.*`, `/swagger`). Esto incluye `$metadata` y las lecturas.
- La identidad es una **cuenta de acceso** (usuario + contraseña) con un rol: **Administrador** o **Usuario**. Qué puede hacer cada rol está en [06 - Roles y propiedad](06-roles-y-propiedad.md).
- La sesión es un **token JWT** que el cliente manda en cada pedido: `Authorization: Bearer <token>`.
- Cambios sobre la cuenta (bloqueo, borrado, rol, contraseña) **cortan la sesión al instante**, sin esperar al vencimiento del token.

## Endpoints de sesión

| Endpoint | Sesión | Descripción |
| --- | --- | --- |
| `POST /auth/login` | No | Cuerpo `{ "usuario", "password" }`. Responde `RespuestaLogin`. |
| `GET /auth/me` | Sí | Cuenta de la sesión actual (`CuentaDto`). |
| `POST /auth/cambiar-password` | Sí | Cuerpo `{ "passwordActual", "passwordNueva" }`. Responde una `RespuestaLogin` **nueva**. |

```jsonc
// RespuestaLogin
{
  "token": "<jwt>",
  "expiraEn": "2026-12-04T22:00:00+00:00",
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
  - Detrás de un proxy, todos los pedidos llegan con la IP del proxy. **Sin definir** mientras no esté definido el hosting (ver [pendientes](pendientes.md)).

### Cambio de contraseña propia

- Faltan datos: 400 "Ingresar la contraseña actual y la nueva."
- Contraseña actual incorrecta: 400 "La contraseña actual no es correcta."
- La nueva tiene que cumplir la [política](#política-de-contraseñas).
- Al cambiarla, el token anterior **deja de valer**; la respuesta trae el token nuevo y la cuenta queda sin la marca `debeCambiarPassword`.

## Token

| Aspecto | Valor |
| --- | --- |
| Algoritmo | HMAC-SHA256 (clave simétrica) |
| Vigencia | 480 minutos (8 h), configurable (`Jwt:MinutosExpiracion`) |
| Tolerancia de reloj | 1 minuto |
| Emisor / audiencia | `SiMaVeh` (configurables) |
| Claims | `sub` (id de la cuenta), `name` (usuario), `email`, `role`, `sello` (security stamp), `usuario_id` (si la cuenta está vinculada) |

- No hay *refresh token*: al vencer, hay que iniciar sesión de nuevo.
- La **clave de firma** (`Jwt:Clave`, de al menos 32 caracteres) es secreta. Va en una variable de entorno (`Jwt__Clave`), **nunca** en un `appsettings` versionado. En desarrollo también puede ir en user-secrets, que solo se cargan en ese entorno.
  - Sin clave válida, la API **no arranca**.
  - En desarrollo, si falta, se genera una efímera: los tokens dejan de valer al reiniciar.

## Vigencia de la sesión (security stamp)

Cada cuenta tiene un *security stamp* que cambia cuando cambia algo sensible. El token lleva el stamp vigente al emitirse (claim `sello`). En cada pedido, la API lo compara con el actual: si no coincide, responde **401**.

| Cambio sobre la cuenta | ¿Corta las sesiones abiertas? |
| --- | --- |
| Bloqueo por un administrador | Sí |
| Borrado | Sí |
| Cambio de rol | Sí |
| Cambio de la persona vinculada | Sí |
| Restablecimiento de la contraseña por un administrador | Sí |
| Cambio de la contraseña propia | Sí, pero la respuesta trae el token nuevo |
| Cambio de email | No |

El stamp vigente se cachea unos 30 segundos, pero la API invalida esa caché cuando hace el cambio, así que el corte es inmediato.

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
