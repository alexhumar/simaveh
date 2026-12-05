using System.Collections.Generic;

namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Roles de las cuentas de acceso.
    /// </summary>
    public static class Roles
    {
        /// <summary>
        /// Administra todas las entidades y las cuentas.
        /// </summary>
        public const string Administrador = "Administrador";

        /// <summary>
        /// Uso diario: gestiona sus vehiculos, services y mantenimientos; el resto es de solo lectura.
        /// </summary>
        public const string Usuario = "Usuario";

        /// <summary>
        /// Todos los roles existentes (de solo lectura).
        /// </summary>
        public static IReadOnlyList<string> Todos { get; } = [Administrador, Usuario];
    }
}
