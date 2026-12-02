using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Matriz de acceso por entity set: que roles pueden escribir (POST, PUT, PATCH, DELETE y $ref).
    /// La lectura esta permitida a cualquier cuenta autenticada.
    /// </summary>
    /// <remarks>
    /// Las entidades del uso diario (vehiculos, services, mantenimientos, telefonos y el perfil del usuario)
    /// tambien las escribe el rol Usuario; el resto (catalogos, geografia, monedas, talleres, reparadores, etc.)
    /// solo el Administrador. Un entity set que no figure aca queda, por defecto, solo para el Administrador.
    /// El filtrado por dueno (que cada usuario escriba solo lo suyo) es una etapa posterior.
    /// </remarks>
    public class PoliticaAccesoEntidades : IPoliticaAccesoEntidades
    {
        //Inmutables: se devuelven a los llamadores y no se pueden modificar (IReadOnlyList de una expresion de coleccion
        //no es un array casteable; FrozenDictionary no admite cambios).
        private static readonly IReadOnlyList<string> SoloAdministrador = [Roles.Administrador];
        private static readonly IReadOnlyList<string> UsoDiario = [Roles.Administrador, Roles.Usuario];

        private static readonly FrozenDictionary<string, IReadOnlyList<string>> EscrituraUsoDiario = new Dictionary<string, IReadOnlyList<string>>
        {
            [EntitySet.Automovil] = UsoDiario,
            [EntitySet.ServicioReparador] = UsoDiario,
            [EntitySet.Mantenimiento] = UsoDiario,
            [EntitySet.Telefono] = UsoDiario,
            [EntitySet.Usuario] = UsoDiario,
        }.ToFrozenDictionary(StringComparer.Ordinal);

        /// <inheritdoc/>
        public IReadOnlyList<string> RolesConEscritura(string entitySet) =>
            EscrituraUsoDiario.TryGetValue(entitySet, out var roles) ? roles : SoloAdministrador;
    }
}
