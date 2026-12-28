using System.Collections.Generic;

namespace SiMaVeh.Api.Constants
{
    public class UriConstants
    {
        public const string PrefijoRutaOData = "simaveh";

        /// <summary>
        /// Ruta del contrato OpenAPI en JSON (fuera del prefijo OData).
        /// </summary>
        public const string ContratoOpenApiJson = "openapi.json";

        /// <summary>
        /// Ruta del contrato OpenAPI en YAML (fuera del prefijo OData).
        /// </summary>
        public const string ContratoOpenApiYaml = "openapi.yaml";

        /// <summary>
        /// Prefijo de la interfaz Swagger UI para explorar el contrato.
        /// </summary>
        public const string PrefijoSwaggerUI = "swagger";

        /// <summary>
        /// Prefijo de las rutas de sesion (fuera del prefijo OData).
        /// </summary>
        public const string Auth = "auth";

        /// <summary>
        /// Inicio de sesion, relativo a <see cref="Auth"/>.
        /// </summary>
        public const string AuthLogin = "login";

        /// <summary>
        /// Cuenta de la sesion actual, relativo a <see cref="Auth"/>.
        /// </summary>
        public const string AuthMe = "me";

        /// <summary>
        /// Cambio de la contrasena propia, relativo a <see cref="Auth"/>.
        /// </summary>
        public const string AuthCambiarPassword = "cambiar-password";

        /// <summary>
        /// Renovacion de la sesion con el token de refresco, relativo a <see cref="Auth"/>.
        /// </summary>
        public const string AuthRefrescar = "refrescar";

        /// <summary>
        /// Cierre de la sesion (revoca el token de refresco), relativo a <see cref="Auth"/>.
        /// </summary>
        public const string AuthCerrarSesion = "cerrar-sesion";

        /// <summary>
        /// Administracion de cuentas.
        /// </summary>
        public const string AuthCuentas = Auth + "/cuentas";

        /// <summary>
        /// Restablecimiento de la contrasena de una cuenta, relativo a <see cref="AuthCuentas"/>/{id}.
        /// </summary>
        public const string AuthCuentasPassword = "password";

        /// <summary>
        /// Proximos mantenimientos de los vehiculos (fuera del prefijo OData).
        /// </summary>
        public const string ProximosMantenimientos = "mantenimientos-proximos";

        /// <summary>
        /// Version de la aplicacion (fuera del prefijo OData).
        /// </summary>
        public const string Version = "version";

        /// <summary>
        /// Pagina del front, dentro de wwwroot (solo si la API lo sirve).
        /// </summary>
        public const string PaginaFront = "index.html";

        /// <summary>
        /// Primer segmento de las rutas de la API: ninguna se deriva al front. Los contratos (openapi.json y openapi.yaml)
        /// no hacen falta, porque las rutas con extension tampoco se derivan.
        /// </summary>
        public static readonly IReadOnlyList<string> PrefijosApi = [PrefijoRutaOData, Auth, Version, ProximosMantenimientos, PrefijoSwaggerUI];
    }
}
