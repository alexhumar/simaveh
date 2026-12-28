using RolesCuenta = SiMaVeh.Api.Constants.Roles;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Matriz de acceso por operacion y entity set. La lectura esta permitida a cualquier cuenta autenticada;
    /// QUE registros ve cada una lo deciden los filtros de propiedad (ConfiguradorFiltrosPropiedad, FiltroPropiedadEntidades).
    /// </summary>
    /// <remarks>
    /// | Entity set           | Alta    | Alta desde padre                         | Modificacion | Baja    |
    /// | Automoviles          | A, U(*) | -                                        | A, U         | A, U    |
    /// | ServiciosReparadores | A       | Automoviles(k)/ServiciosReparadores: A,U | A, U         | A, U    |
    /// | Mantenimientos       | A       | ServiciosReparadores(k)/Mantenimientos   | A, U         | A, U    |
    /// | Telefonos            | A       | Usuarios(k)/Telefonos: A, U              | A, U         | A, U    |
    /// | Usuarios             | A       | -                                        | A, U         | A       |
    /// | EquipamientosAirbags | -       | -                                        | -            | -       |
    /// | UbicacionesPieza     | -       | -                                        | -            | -       |
    /// | resto                | A       | -                                        | A            | A       |
    /// (*) el Usuario queda como dueno automaticamente. Los hijos se crean desde su padre: un alta suelta no tendria dueno.
    /// Para el rol Usuario, los filtros de propiedad restringen ademas las modificaciones y bajas a sus propios registros.
    /// Una combinacion que no figure aca queda solo para el Administrador.
    /// </remarks>
    public class PoliticaAccesoEntidades : IPoliticaAccesoEntidades
    {
        //Inmutables: se devuelven a los llamadores y no se pueden modificar (IReadOnlyList de una expresion de coleccion
        //no es un array casteable; FrozenSet no admite cambios).
        private static readonly IReadOnlyList<string> SoloAdministrador = [RolesCuenta.Administrador];
        private static readonly IReadOnlyList<string> UsoDiario = [RolesCuenta.Administrador, RolesCuenta.Usuario];
        private static readonly IReadOnlyList<string> Ninguno = [];

        //Catalogos calculados: el Id sale de sus datos (decision del 2026-12-26). Se leen y se asignan a los modelos y
        //piezas, pero nadie los crea, modifica ni borra.
        private static readonly FrozenSet<string> SoloLectura = new[]
        {
            EntitySet.EquipamientoAirbag, EntitySet.UbicacionPieza
        }.ToFrozenSet(StringComparer.Ordinal);

        private static readonly FrozenSet<string> AltaUsoDiario = new[] { EntitySet.Automovil }.ToFrozenSet(StringComparer.Ordinal);

        private static readonly FrozenSet<string> AltaDesdePadreUsoDiario = new[]
        {
            Clave(EntitySet.Automovil, EntitySet.ServicioReparador),
            Clave(EntitySet.ServicioReparador, EntitySet.Mantenimiento),
            Clave(EntitySet.Usuario, EntitySet.Telefono),
        }.ToFrozenSet(StringComparer.Ordinal);

        private static readonly FrozenSet<string> ModificacionUsoDiario = new[]
        {
            EntitySet.Automovil, EntitySet.ServicioReparador, EntitySet.Mantenimiento, EntitySet.Telefono, EntitySet.Usuario
        }.ToFrozenSet(StringComparer.Ordinal);

        private static readonly FrozenSet<string> BajaUsoDiario = new[]
        {
            EntitySet.Automovil, EntitySet.ServicioReparador, EntitySet.Mantenimiento, EntitySet.Telefono
        }.ToFrozenSet(StringComparer.Ordinal);

        /// <inheritdoc/>
        public IReadOnlyList<string> Roles(OperacionEntidad operacion, string entitySet, string navegacion = null)
        {
            if (SoloLectura.Contains(entitySet ?? string.Empty))
            {
                return Ninguno;
            }

            var usoDiario = operacion switch
            {
                OperacionEntidad.Alta => AltaUsoDiario.Contains(entitySet ?? string.Empty),
                OperacionEntidad.AltaDesdePadre => navegacion != null && AltaDesdePadreUsoDiario.Contains(Clave(entitySet, navegacion)),
                OperacionEntidad.Modificacion => ModificacionUsoDiario.Contains(entitySet ?? string.Empty),
                OperacionEntidad.Baja => BajaUsoDiario.Contains(entitySet ?? string.Empty),
                _ => false
            };

            return usoDiario ? UsoDiario : SoloAdministrador;
        }

        //Las navegaciones de coleccion de estos padres se llaman igual que el entity set del hijo.
        private static string Clave(string entitySetPadre, string navegacion) => $"{entitySetPadre}/{navegacion}";
    }
}
