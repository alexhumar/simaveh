using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using System.Collections.Generic;
using System.Linq;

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

            documento.Paths[$"{Auth}/{UriConstants.AuthLogin}"] = Item(OperationType.Post, new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.Login",
                Summary = "Inicia sesion y devuelve un token JWT.",
                RequestBody = Cuerpo(EsquemaSolicitudLogin),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Sesion iniciada.", Ref(EsquemaRespuestaLogin)),
                    ["400"] = Json("Faltan el usuario o la contrasena.", Ref(EsquemaMensajes)),
                    ["401"] = Json("Credenciales invalidas o cuenta bloqueada.", Ref(EsquemaMensajes)),
                    ["429"] = Json("Demasiados intentos desde la misma IP: esperar lo que indica Retry-After.", Ref(EsquemaMensajes))
                }
            });

            documento.Paths[$"{Auth}/{UriConstants.AuthMe}"] = Item(OperationType.Get, Protegida(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.Me",
                Summary = "Cuenta de la sesion actual.",
                Responses = new OpenApiResponses { ["200"] = Json("Cuenta actual.", Ref(EsquemaCuenta)) }
            }));

            documento.Paths[$"{Auth}/{UriConstants.AuthCambiarPassword}"] = Item(OperationType.Post, Protegida(new OpenApiOperation
            {
                Tags = [new OpenApiTag { Name = TagAuth }],
                OperationId = "Auth.CambiarPassword",
                Summary = "Cambia la contrasena de la cuenta actual y devuelve un token nuevo (el anterior deja de valer).",
                RequestBody = Cuerpo(EsquemaCambioPassword),
                Responses = new OpenApiResponses
                {
                    ["200"] = Json("Contrasena cambiada; sesion renovada.", Ref(EsquemaRespuestaLogin)),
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
            documento.Paths[Cuentas] = cuentas;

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
            documento.Paths[$"{Cuentas}/{{id}}"] = cuenta;

            documento.Paths[$"{Cuentas}/{{id}}/{UriConstants.AuthCuentasPassword}"] = Item(OperationType.Post, Administrador(new OpenApiOperation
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
            static OpenApiSchema Rol() => new() { Type = "string", Enum = [.. Roles.Todos.Select(r => new OpenApiString(r))] };
            //Con rol Usuario hay que indicar usuarioId (existente) o nuevoUsuario (se crea en el mismo paso), no ambos.
            static OpenApiSchema NuevoUsuario() => new()
            {
                Reference = new OpenApiReference { Type = ReferenceType.Schema, Id = EsquemaNuevoUsuario },
                Nullable = true
            };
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
                ["usuarioId"] = IdUsuario(),
                ["nuevoUsuario"] = NuevoUsuario()
            }, "usuario", "password", "rol");

            esquemas[EsquemaModificacionCuenta] = Objeto(new()
            {
                ["email"] = Texto(nullable: true),
                ["rol"] = Rol(),
                ["bloqueada"] = new() { Type = "boolean" },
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
