using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Nombres en plural, para los mensajes, de las entidades que pueden impedir un borrado (las que tienen una clave
    /// foranea hacia otra). Son los mismos que usa el front.
    /// </summary>
    /// <remarks>
    /// Una entidad nueva con una relacion 1:N necesita su nombre aca: lo verifica un test (NombresEntidadesTests).
    /// </remarks>
    public static class NombresEntidades
    {
        private static readonly Dictionary<Type, string> Plurales = new()
        {
            [typeof(Cuenta)] = "cuentas",
            [typeof(Direccion)] = "direcciones",
            [typeof(EntidadReparadora)] = "entidades reparadoras",
            [typeof(FuenteEnergia)] = "fuentes de energía",
            [typeof(GrupoModelo)] = "grupos de modelo",
            [typeof(Localidad)] = "localidades",
            [typeof(Mantenimiento)] = "mantenimientos",
            [typeof(ModeloVehiculo)] = "modelos de vehículo",
            [typeof(Neumatico)] = "neumáticos",
            [typeof(Partido)] = "partidos",
            [typeof(PeriodicidadMantenimiento)] = "periodicidades de mantenimiento",
            [typeof(Persona)] = "usuarios o reparadores",
            [typeof(Pieza)] = "piezas",
            [typeof(PresionNeumatico)] = "presiones de neumático",
            [typeof(Provincia)] = "provincias",
            [typeof(Recambio)] = "repuestos o kits",
            [typeof(Repuesto)] = "repuestos",
            [typeof(ServicioReparador)] = "servicios de reparadores",
            [typeof(Telefono)] = "teléfonos",
            [typeof(TipoCambio)] = "tipos de cambio",
            [typeof(Vehiculo)] = "automóviles"
        };

        /// <summary>
        /// Nombre en plural, o null si no esta definido.
        /// </summary>
        public static string Plural(Type tipo) => Plurales.GetValueOrDefault(tipo);

        /// <summary>
        /// Lista de nombres en orden alfabetico y sin repetir (ej. "grupos de modelo, neumáticos").
        /// </summary>
        public static string Listar(IEnumerable<Type> tipos) =>
            string.Join(", ", tipos.Select(t => Plural(t) ?? t.Name).Distinct().Order(StringComparer.Ordinal));
    }
}
