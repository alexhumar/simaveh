using SiMaVeh.Domain.DataSeed.Models;
using SiMaVeh.Domain.Enums;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces
{
    /// <summary>
    /// Interfaz de Datos Entidad Builder
    /// </summary>
    public interface IDatosEntidadBuilder
    {
        /// <summary>
        /// Build datos entidad general
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        DatosEntidad Build(long id, string nombre, string descripcion = null);

        /// <summary>
        /// Build datos moneda
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        DatosMoneda Build(string id, string nombre);

        /// <summary>
        /// Build datos marca
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="categorias"></param>
        /// <returns></returns>
        DatosMarca Build(long id, string nombre, IEnumerable<DatosEntidad> categorias);

        /// <summary>
        /// Build datos ubicacion pieza
        /// </summary>
        /// <param name="izquierda"></param>
        /// <param name="superior"></param>
        /// <returns></returns>
        DatosUbicacionPieza Build(bool izquierda, bool superior);

        /// <summary>
        /// Build datos equipamiento airbags
        /// </summary>
        /// <param name="conductor"></param>
        /// <param name="acompanante"></param>
        /// <param name="delanteroIzquierdo"></param>
        /// <param name="delanteroDerecho"></param>
        /// <param name="traseroIzquierdo"></param>
        /// <param name="traseroDerecho"></param>
        /// <returns></returns>
        DatosEquipamientoAirbags Build(bool conductor, bool acompanante, TipoAirbagLateral delanteroIzquierdo,
            TipoAirbagLateral delanteroDerecho, TipoAirbagLateral traseroIzquierdo, TipoAirbagLateral traseroDerecho);

        /// <summary>
        /// Build datos fuente energia
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="marca"></param>
        /// <param name="tipoFuenteEnergia"></param>
        /// <returns></returns>
        DatosFuenteEnergia Build(long id, string nombre, DatosMarca marca, DatosEntidad tipoFuenteEnergia);

        /// <summary>
        /// Build datos pieza
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="ubicacionPieza"></param>
        /// <returns></returns>
        DatosPieza BuildPieza(long id, string nombre, string descripcion, DatosUbicacionPieza ubicacionPieza = null);

        /// <summary>
        /// Build datos aceite
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="viscosidadSAEBajaTemperatura"></param>
        /// <param name="viscosidadSAEAltaTemperatura"></param>
        /// <returns></returns>
        DatosAceite BuildAceite(long id, string nombre, string descripcion, int viscosidadSAEBajaTemperatura, int viscosidadSAEAltaTemperatura);

        /// <summary>
        /// Build datos repuesto
        /// </summary>
        /// <param name="id"></param>
        /// <param name="codigoIdentificador"></param>
        /// <param name="marca"></param>
        /// <param name="targetMantenimiento"></param>
        /// <returns></returns>
        DatosRepuesto BuildRepuesto(long id, string codigoIdentificador, DatosMarca marca, DatosEntidadBase<long> targetMantenimiento);

        /// <summary>
        /// Build datos kit
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="marca"></param>
        /// <param name="repuestos"></param>
        /// <returns></returns>
        DatosKit BuildKit(long id, string nombre, string descripcion, DatosMarca marca, IReadOnlyCollection<DatosRepuesto> repuestos);

        /// <summary>
        /// Build datos periodicidad mantenimiento
        /// </summary>
        /// <param name="id"></param>
        /// <param name="repuesto"></param>
        /// <param name="kilometros"></param>
        /// <param name="anios"></param>
        /// <returns></returns>
        DatosPeriodicidadMantenimiento BuildPeriodicidadMantenimiento(long id, DatosRepuesto repuesto, long? kilometros = null, int? anios = null);

        /// <summary>
        /// Build datos entidad reparadora
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="tipoEntidadReparadora"></param>
        /// <returns></returns>
        DatosEntidadReparadora BuildEntidadReparadora(long id, string nombre, DatosEntidad tipoEntidadReparadora);

        /// <summary>
        /// Build datos grupo modelo
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="marca"></param>
        /// <param name="modelos"></param>
        /// <returns></returns>
        DatosGrupoModelo BuildGrupoModelo(long id, string nombre, DatosMarca marca, IReadOnlyCollection<DatosModeloVehiculo> modelos);
    }
}
