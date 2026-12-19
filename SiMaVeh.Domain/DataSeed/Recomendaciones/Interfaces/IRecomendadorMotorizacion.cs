using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces
{
    /// <summary>
    /// Interfaz de RecomendadorMotorizacion
    /// </summary>
    public interface IRecomendadorMotorizacion
    {
        /// <summary>
        /// Tipo de fuente de energia principal
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        DatosEntidad GetTipoFuenteEnergia(Motorizacion motorizacion);

        /// <summary>
        /// Combustibles y cargas electricas recomendadas
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        IReadOnlyCollection<DatosFuenteEnergia> GetFuentesEnergia(Motorizacion motorizacion);

        /// <summary>
        /// Repuestos genericos recomendados
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        IReadOnlyCollection<DatosRepuesto> GetRepuestos(Motorizacion motorizacion);
    }
}
