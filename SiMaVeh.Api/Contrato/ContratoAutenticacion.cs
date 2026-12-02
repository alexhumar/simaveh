using Microsoft.OpenApi.Models;
using SiMaVeh.Api.Constants;
using System.Collections.Generic;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Describe en el contrato la autenticacion: el esquema bearer y las operaciones de /auth
    /// (AuthController y CuentasController, fuera del prefijo OData).
    /// </summary>
    /// <remarks>
    /// Como /version, estas rutas no salen del modelo EDM: se describen a mano. Los tests de ContratoTests verifican
    /// que cada ruta de /auth registrada este en el contrato y viceversa.
    /// </remarks>
    internal static class ContratoAutenticacion
    {
        private const string TagAuth = "Auth";
        private const string TagCuentas = "Cuentas";
        private const string EsquemaMensajes = "ErroresValidacion";

        internal const string EsquemaCuenta = "Cuenta";
        private const string EsquemaSolicitudLogin = "SolicitudLogin";
        private const string EsquemaRespuestaLogin = "RespuestaLogin";
        private const string EsquemaCambioPassword = "SolicitudCambioPassword";
        private const string EsquemaAltaCuenta = "SolicitudAltaCuenta";
        private const string EsquemaModificacionCuenta = "SolicitudModificacionCuenta";
        private const string EsquemaRestablecerPassword = "SolicitudRestablecerPassword";

        internal static void Agregar(OpenApiDocument documento)
        {
            documento.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();
            GeneradorContratoOpenApi.AgregarEsquemaSeguridad(documento);
            AgregarEsquemas(documento.Components.Schemas);

            documento.Paths["/auth/login"] = Item(OperationType.Post, new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.Login",
                Summary = "Inicia sesion y devuelve un token JWT.",
                RequestBody = Cuerpo(EsquemaSolicitudLogin),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Sesion iniciada.", Ref(EsquemaRespuestaLogin)),
                    ["400"] = Json("Faltan el usuario o la contrasena.", Ref(EsquemaMensajes)),
                    ["401"] = Json("Credenciales invalidas o cuenta bloqueada.", Ref(EsquemaMensajes))
                }
            });

            documento.Paths["/auth/me"] = Item(OperationType.Get, Protegida(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.Me",
                Summary = "Cuenta de la sesion actual.",
                Responses = new OpenApiResponses { ["200"] = Json("Cuenta actual.", Ref(EsquemaCuenta)) }
            }));

            documento.Paths["/auth/cambiar-password"] = Item(OperationType.Post, Protegida(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.CambiarPassword",
                Summary = "Cambia la contrasena de la cuenta actual.",
                RequestBody = Cuerpo(EsquemaCambioPassword),
                Responses = new OpenApiResponses
                {
                    ["204"] = new OpenApiResponse { Description = "Contrasena cambiada." },
                    ["400"] = Json("Contrasena actual incorrecta o la nueva no cumple la politica.", Ref(EsquemaMensajes))
                }
            }));

            var cuentas = new OpenApiPathItem();
            cuentas.Operations[OperationType.Get] = Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
                OperationId = "Cuentas.ListCuentas",
                Summary = "Lista las cuentas de acceso.",
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Cuentas.", new OpenApiSchema { Type = "array", Items = Ref(EsquemaCuenta) })
                }
            });
            cuentas.Operations[OperationType.Post] = Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
                OperationId = "Cuentas.CreateCuenta",
                Summary = "Crea una cuenta de acceso (la contrasena queda marcada para cambiar).",
                RequestBody = Cuerpo(EsquemaAltaCuenta),
                Responses = new OpenApiResponses
                {
                    ["201"] = Json("Cuenta creada.", Ref(EsquemaCuenta)),
                    ["400"] = Json("Errores de validacion.", Ref(EsquemaMensajes))
                }
            });
            documento.Paths["/auth/cuentas"] = cuentas;

            var cuenta = new OpenApiPathItem();
            cuenta.Operations[OperationType.Get] = Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
                OperationId = "Cuentas.GetCuenta",
                Summary = "Obtiene una cuenta.",
                Parameters = [ParametroId()],
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Cuenta.", Ref(EsquemaCuenta)),
                    ["404"] = new OpenApiResponse { Description = "No existe la cuenta." }
                }
            });
            cuenta.Operations[OperationType.Put] = Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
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
            cuenta.Operations[OperationType.Delete] = Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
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
            documento.Paths["/auth/cuentas/{id}"] = cuenta;

            documento.Paths["/auth/cuentas/{id}/password"] = Item(OperationType.Post, Administrador(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagCuentas }],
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

        private static void AgregarEsquemas(IDictionary<string, OpenApiSchema> esquemas)
        {
            static OpenApiSchema Texto(bool nullable = false) => new() { Type = "string", Nullable = nullable };
            static OpenApiSchema Rol() => new() { Type = "string", Enum = [.. System.Linq.Enumerable.Select(Roles.Todos, r => new Microsoft.OpenApi.Any.OpenApiString(r))] };
            static OpenApiSchema IdUsuario() => new() { Type = "integer", Format = "int64", Nullable = true, Description = "Id del Usuario del dominio vinculado." };

            esquemas[EsquemaCuenta] = Objeto(new()
            {
                ["id"] = new() { Type = "integer", Format = "int64" },
                ["usuario"] = Texto(),
                ["email"] = Texto(nullable: true),
                ["roles"] = new() { Type = "array", Items = Rol() },
                ["usuarioId"] = IdUsuario(),
                ["bloqueada"] = new() { Type = "boolean" },
                ["debeCambiarPassword"] = new() { Type = "boolean", Description = "La contrasena fue asignada por otra persona y conviene cambiarla." }
            }, "id", "usuario", "roles", "bloqueada", "debeCambiarPassword");

            esquemas[EsquemaSolicitudLogin] = Objeto(new() { ["usuario"] = Texto(), ["password"] = Texto() }, "usuario", "password");

            esquemas[EsquemaRespuestaLogin] = Objeto(new()
            {
                ["token"] = Texto(),
                ["expiraEn"] = new() { Type = "string", Format = "date-time" },
                ["cuenta"] = Ref(EsquemaCuenta)
            }, "token", "expiraEn", "cuenta");

            esquemas[EsquemaCambioPassword] = Objeto(new() { ["passwordActual"] = Texto(), ["passwordNueva"] = Texto() }, "passwordActual", "passwordNueva");

            esquemas[EsquemaAltaCuenta] = Objeto(new()
            {
                ["usuario"] = Texto(),
                ["email"] = Texto(nullable: true),
                ["password"] = Texto(),
                ["rol"] = Rol(),
                ["usuarioId"] = IdUsuario()
            }, "usuario", "password", "rol");

            esquemas[EsquemaModificacionCuenta] = Objeto(new()
            {
                ["email"] = Texto(nullable: true),
                ["rol"] = Rol(),
                ["bloqueada"] = new() { Type = "boolean" },
                ["usuarioId"] = IdUsuario()
            }, "rol", "bloqueada");

            esquemas[EsquemaRestablecerPassword] = Objeto(new() { ["password"] = Texto() }, "password");
        }

        private static OpenApiOperation Protegida(OpenApiOperation operacion)
        {
            GeneradorContratoOpenApi.RequiereAutenticacion(operacion);
            return operacion;
        }

        private static OpenApiOperation Administrador(OpenApiOperation operacion)
        {
            Protegida(operacion);
            GeneradorContratoOpenApi.RequiereRoles(operacion, [Roles.Administrador]);
            return operacion;
        }

        private static OpenApiPathItem Item(OperationType metodo, OpenApiOperation operacion)
        {
            var item = new OpenApiPathItem();
            item.Operations[metodo] = operacion;
            return item;
        }

        private static OpenApiParameter ParametroId() => new()
        {
            Name = "id",
            In = ParameterLocation.Path,
            Required = true,
            Schema = new OpenApiSchema { Type = "integer", Format = "int64" }
        };

        private static OpenApiSchema Objeto(Dictionary<string, OpenApiSchema> propiedades, params string[] requeridas) => new()
        {
            Type = "object",
            Properties = propiedades,
            Required = new HashSet<string>(requeridas)
        };

        private static OpenApiSchema Ref(string id) => new() { Reference = new OpenApiReference { Type = ReferenceType.Schema, Id = id } };

        private static OpenApiRequestBody Cuerpo(string esquema) => new()
        {
            Required = true,
            Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = new() { Schema = Ref(esquema) } }
        };

        private static OpenApiResponse Json(string descripcion, OpenApiSchema esquema) => new()
        {
            Description = descripcion,
            Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = new() { Schema = esquema } }
        };
    }
}
