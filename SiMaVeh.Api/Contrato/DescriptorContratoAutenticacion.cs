using Microsoft.OpenApi;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Describe en el contrato las operaciones de /auth (AuthController y CuentasController, fuera del prefijo OData)
    /// y sus esquemas. La seguridad de cada operacion la declara <see cref="IDescriptorSeguridadContrato"/>.
    /// </summary>
    /// <remarks>
    /// Como /version, estas rutas no salen del modelo EDM: se describen a mano. ContratoSeguridadTests verifica que cada
    /// ruta de /auth registrada este en el contrato y viceversa. Los helpers private static que arman esquemas son
    /// funciones puras sin dependencias.
    /// </remarks>
    public class DescriptorContratoAutenticacion(IDescriptorSeguridadContrato seguridad) : IDescriptorContratoAutenticacion
    {
        private const string TagAuth = "Auth";
        private const string TagCuentas = "Cuentas";
        private const string EsquemaMensajes = "ErroresValidacion";

        private const string EsquemaCuenta = "Cuenta";
        private const string EsquemaSolicitudLogin = "SolicitudLogin";
        private const string EsquemaRespuestaLogin = "RespuestaLogin";
        private const string EsquemaCambioPassword = "SolicitudCambioPassword";
        private const string EsquemaRefresco = "SolicitudRefresco";
        private const string EsquemaAltaCuenta = "SolicitudAltaCuenta";
        private const string EsquemaModificacionCuenta = "SolicitudModificacionCuenta";
        private const string EsquemaRestablecerPassword = "SolicitudRestablecerPassword";
        private const string EsquemaNuevoUsuario = "SolicitudNuevoUsuario";

        private static readonly string Auth = $"/{UriConstants.Auth}";
        private static readonly string Cuentas = $"/{UriConstants.AuthCuentas}";

        /// <inheritdoc/>
        public void Agregar(OpenApiDocument documento)
        {
            AgregarEsquemas(documento.Components.Schemas);

            documento.Paths[$"{Auth}/{UriConstants.AuthLogin}"] = Item(HttpMethod.Post, new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagAuth) },
                OperationId = "Auth.Login",
                Summary = "Inicia sesion: devuelve el token de acceso (JWT) y el de refresco.",
                RequestBody = Cuerpo(EsquemaSolicitudLogin),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Sesion iniciada.", Ref(EsquemaRespuestaLogin)),
                    ["400"] = Json("Faltan el usuario o la contrasena.", Ref(EsquemaMensajes)),
                    ["401"] = Json("Credenciales invalidas o cuenta bloqueada.", Ref(EsquemaMensajes)),
                    ["429"] = Json("Demasiados intentos desde la misma IP: esperar lo que indica Retry-After.", Ref(EsquemaMensajes))
                }
            });

            documento.Paths[$"{Auth}/{UriConstants.AuthMe}"] = Item(HttpMethod.Get, Protegida(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagAuth) },
                OperationId = "Auth.Me",
                Summary = "Cuenta de la sesion actual.",
                Responses = new OpenApiResponses { ["200"] = Json("Cuenta actual.", Ref(EsquemaCuenta)) }
            }));

            documento.Paths[$"{Auth}/{UriConstants.AuthCambiarPassword}"] = Item(HttpMethod.Post, Protegida(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagAuth) },
                OperationId = "Auth.CambiarPassword",
                Summary = "Cambia la contrasena de la cuenta actual y devuelve una sesion nueva (los tokens anteriores, de acceso y de refresco, dejan de valer).",
                RequestBody = Cuerpo(EsquemaCambioPassword),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Contrasena cambiada; sesion renovada.", Ref(EsquemaRespuestaLogin)),
                    ["400"] = Json("Contrasena actual incorrecta o la nueva no cumple la politica.", Ref(EsquemaMensajes))
                }
            }));

            documento.Paths[$"{Auth}/{UriConstants.AuthRefrescar}"] = Item(HttpMethod.Post, new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagAuth) },
                OperationId = "Auth.Refrescar",
                Summary = "Renueva la sesion con el token de refresco: devuelve tokens nuevos (el de refresco presentado deja de valer).",
                Description = "Cada token de refresco se canjea una sola vez. Presentar uno ya canjeado corta la sesion, salvo apenas despues del canje (dos pestañas a la vez).",
                RequestBody = Cuerpo(EsquemaRefresco),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Sesion renovada.", Ref(EsquemaRespuestaLogin)),
                    ["400"] = Json("Falta el token de refresco.", Ref(EsquemaMensajes)),
                    ["401"] = Json("El token de refresco no vale: vencio, se revoco o ya se canjeo, o la cuenta cambio (contrasena, rol, bloqueo).", Ref(EsquemaMensajes))
                }
            });

            documento.Paths[$"{Auth}/{UriConstants.AuthCerrarSesion}"] = Item(HttpMethod.Post, new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagAuth) },
                OperationId = "Auth.CerrarSesion",
                Summary = "Cierra la sesion: el token de refresco deja de valer.",
                RequestBody = Cuerpo(EsquemaRefresco),
                Responses = new OpenApiResponses { ["204"] = new OpenApiResponse { Description = "Sesion cerrada (tambien si el token no existia)." } }
            });

            var cuentas = new OpenApiPathItem { Operations = [] };
            cuentas.Operations[HttpMethod.Get] = Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.ListCuentas",
                Summary = "Lista las cuentas de acceso.",
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Cuentas.", new OpenApiSchema { Type = JsonSchemaType.Array, Items = Ref(EsquemaCuenta) })
                }
            });
            cuentas.Operations[HttpMethod.Post] = Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.CreateCuenta",
                Summary = "Crea una cuenta de acceso (la contrasena queda marcada para cambiar).",
                RequestBody = Cuerpo(EsquemaAltaCuenta),
                Responses = new OpenApiResponses
                {
                    ["201"] = Json("Cuenta creada.", Ref(EsquemaCuenta)),
                    ["400"] = Json("Errores de validacion.", Ref(EsquemaMensajes))
                }
            });
            documento.Paths[Cuentas] = cuentas;

            var cuenta = new OpenApiPathItem { Operations = [] };
            cuenta.Operations[HttpMethod.Get] = Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.GetCuenta",
                Summary = "Obtiene una cuenta.",
                Parameters = [ParametroId()],
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Cuenta.", Ref(EsquemaCuenta)),
                    ["404"] = new OpenApiResponse { Description = "No existe la cuenta." }
                }
            });
            cuenta.Operations[HttpMethod.Put] = Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.UpdateCuenta",
                Summary = "Modifica email, rol, bloqueo y Usuario vinculado.",
                Parameters = [ParametroId()],
                RequestBody = Cuerpo(EsquemaModificacionCuenta),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Cuenta modificada.", Ref(EsquemaCuenta)),
                    ["400"] = Json("Errores de validacion (incluye dejar el sistema sin administradores activos).", Ref(EsquemaMensajes)),
                    ["404"] = new OpenApiResponse { Description = "No existe la cuenta." }
                }
            });
            cuenta.Operations[HttpMethod.Delete] = Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.DeleteCuenta",
                Summary = "Borra una cuenta (no la propia ni el ultimo administrador activo).",
                Parameters = [ParametroId()],
                Responses = new OpenApiResponses
                {
                    ["204"] = new OpenApiResponse { Description = "Cuenta borrada." },
                    ["400"] = Json("No se puede borrar.", Ref(EsquemaMensajes)),
                    ["404"] = new OpenApiResponse { Description = "No existe la cuenta." }
                }
            });
            documento.Paths[$"{Cuentas}/{{id}}"] = cuenta;

            documento.Paths[$"{Cuentas}/{{id}}/{UriConstants.AuthCuentasPassword}"] = Item(HttpMethod.Post, Administrador(new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(TagCuentas) },
                OperationId = "Cuentas.RestablecerPassword",
                Summary = "Restablece la contrasena de una cuenta (queda marcada para cambiar).",
                Parameters = [ParametroId()],
                RequestBody = Cuerpo(EsquemaRestablecerPassword),
                Responses = new OpenApiResponses
                {
                    ["204"] = new OpenApiResponse { Description = "Contrasena restablecida." },
                    ["400"] = Json("La contrasena no cumple la politica.", Ref(EsquemaMensajes)),
                    ["404"] = new OpenApiResponse { Description = "No existe la cuenta." }
                }
            }));
        }

        private static void AgregarEsquemas(IDictionary<string, IOpenApiSchema> esquemas)
        {
            static OpenApiSchema Texto(bool nullable = false) => new() { Type = nullable ? JsonSchemaType.String | JsonSchemaType.Null : JsonSchemaType.String };
            static OpenApiSchema Rol() => new() { Type = JsonSchemaType.String, Enum = [.. Roles.Todos.Select(r => (JsonNode)r)] };
            //Con rol Usuario hay que indicar usuarioId (existente) o nuevoUsuario (se crea en el mismo paso), no ambos.
            static OpenApiSchemaReference NuevoUsuario() => Ref(EsquemaNuevoUsuario);
            static OpenApiSchema IdUsuario() => new() { Type = JsonSchemaType.Integer | JsonSchemaType.Null, Format = "int64", Description = "Id del Usuario del dominio vinculado." };

            esquemas[EsquemaCuenta] = Objeto(new()
            {
                ["id"] = new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int64" },
                ["usuario"] = Texto(),
                ["email"] = Texto(nullable: true),
                ["roles"] = new OpenApiSchema { Type = JsonSchemaType.Array, Items = Rol() },
                ["usuarioId"] = IdUsuario(),
                ["bloqueada"] = new OpenApiSchema { Type = JsonSchemaType.Boolean },
                ["debeCambiarPassword"] = new OpenApiSchema { Type = JsonSchemaType.Boolean, Description = "La contrasena fue asignada por otra persona y conviene cambiarla." }
            }, "id", "usuario", "roles", "bloqueada", "debeCambiarPassword");

            esquemas[EsquemaSolicitudLogin] = Objeto(new() { ["usuario"] = Texto(), ["password"] = Texto() }, "usuario", "password");

            esquemas[EsquemaRespuestaLogin] = Objeto(new()
            {
                ["token"] = new OpenApiSchema { Type = JsonSchemaType.String, Description = "Token de acceso (JWT), para Authorization: Bearer." },
                ["expiraEn"] = new OpenApiSchema { Type = JsonSchemaType.String, Format = "date-time" },
                ["tokenRefresco"] = new OpenApiSchema { Type = JsonSchemaType.String, Description = "Token de refresco, para POST /auth/refrescar y /auth/cerrar-sesion. Se canjea una sola vez." },
                ["tokenRefrescoExpiraEn"] = new OpenApiSchema { Type = JsonSchemaType.String, Format = "date-time" },
                ["cuenta"] = Ref(EsquemaCuenta)
            }, "token", "expiraEn", "tokenRefresco", "tokenRefrescoExpiraEn", "cuenta");

            esquemas[EsquemaRefresco] = Objeto(new() { ["tokenRefresco"] = Texto() }, "tokenRefresco");

            esquemas[EsquemaCambioPassword] = Objeto(new() { ["passwordActual"] = Texto(), ["passwordNueva"] = Texto() }, "passwordActual", "passwordNueva");

            esquemas[EsquemaAltaCuenta] = Objeto(new()
            {
                ["usuario"] = Texto(),
                ["email"] = Texto(nullable: true),
                ["password"] = Texto(),
                ["rol"] = Rol(),
                ["usuarioId"] = IdUsuario(),
                ["nuevoUsuario"] = NuevoUsuario()
            }, "usuario", "password", "rol");

            esquemas[EsquemaModificacionCuenta] = Objeto(new()
            {
                ["email"] = Texto(nullable: true),
                ["rol"] = Rol(),
                ["bloqueada"] = new OpenApiSchema { Type = JsonSchemaType.Boolean },
                ["usuarioId"] = IdUsuario(),
                ["nuevoUsuario"] = NuevoUsuario()
            }, "rol", "bloqueada");

            esquemas[EsquemaNuevoUsuario] = Objeto(new()
            {
                ["nombre"] = Texto(),
                ["apellido"] = Texto(),
                ["numeroDocumento"] = Texto()
            }, "nombre", "apellido", "numeroDocumento");

            esquemas[EsquemaRestablecerPassword] = Objeto(new() { ["password"] = Texto() }, "password");
        }

        private OpenApiOperation Protegida(OpenApiOperation operacion)
        {
            seguridad.RequiereAutenticacion(operacion);
            return operacion;
        }

        private OpenApiOperation Administrador(OpenApiOperation operacion)
        {
            Protegida(operacion);
            seguridad.RequiereRoles(operacion, [Roles.Administrador]);
            return operacion;
        }

        private static OpenApiPathItem Item(HttpMethod metodo, OpenApiOperation operacion)
        {
            return new OpenApiPathItem { Operations = new() { [metodo] = operacion } };
        }

        private static OpenApiParameter ParametroId() => new()
        {
            Name = "id",
            In = ParameterLocation.Path,
            Required = true,
            Schema = new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int64" }
        };

        private static OpenApiSchema Objeto(Dictionary<string, IOpenApiSchema> propiedades, params string[] requeridas) => new()
        {
            Type = JsonSchemaType.Object,
            Properties = propiedades,
            Required = new HashSet<string>(requeridas)
        };

        private static OpenApiSchemaReference Ref(string id) => new(id);

        private static OpenApiRequestBody Cuerpo(string esquema) => new()
        {
            Required = true,
            Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = new() { Schema = Ref(esquema) } }
        };

        private static OpenApiResponse Json(string descripcion, IOpenApiSchema esquema) => new()
        {
            Description = descripcion,
            Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = new() { Schema = esquema } }
        };
    }
}
