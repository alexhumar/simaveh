using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.FixtureGetters
{
    /// <summary>
    /// Fixture getter de periodicidades de mantenimiento
    /// </summary>
    /// <remarks>
    /// Son valores orientativos, default de cada repuesto. Prevalece la periodicidad del modelo, si existe.
    /// </remarks>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="fixtureRepuesto"></param>
    public class PeriodicidadMantenimientoFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IFixtureRepuesto fixtureRepuesto) : IFixtureGetter<DatosPeriodicidadMantenimiento>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosPeriodicidadMantenimiento> Get()
        {
            return
            [
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(1, GetRepuesto(Constants.Fluidos.Fluido.AceiteMotor), kilometros: 10000, anios: 1),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(2, GetRepuesto(Constants.Piezas.Pieza.FiltroAceite), kilometros: 10000, anios: 1),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(3, GetRepuesto(Constants.Piezas.Pieza.FiltroAire), kilometros: 20000, anios: 2),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(4, GetRepuesto(Constants.Piezas.Pieza.FiltroCombustible), kilometros: 20000, anios: 2),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(5, GetRepuesto(Constants.Piezas.Pieza.FiltroHabitaculo), kilometros: 15000, anios: 1),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(6, GetRepuesto(Constants.Piezas.Pieza.Bujias), kilometros: 40000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(7, GetRepuesto(Constants.Fluidos.Fluido.Refrigerante), kilometros: 60000, anios: 3),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(8, GetRepuesto(Constants.Fluidos.Fluido.LiquidoFrenos), anios: 2),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(9, GetRepuesto(Constants.Piezas.Pieza.PastillasDelanteras), kilometros: 40000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(10, GetRepuesto(Constants.Piezas.Pieza.PastillasTraseras), kilometros: 60000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(11, GetRepuesto(Constants.Piezas.Pieza.DiscosDelanteros), kilometros: 80000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(12, GetRepuesto(Constants.Piezas.Pieza.DiscosTraseros), kilometros: 100000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(13, GetRepuesto(Constants.Piezas.Pieza.CintasFreno), kilometros: 60000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(14, GetRepuesto(Constants.Piezas.Pieza.Bateria), anios: 4),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(15, GetRepuesto(Constants.Piezas.Pieza.EscobillasDelanteras), anios: 1),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(16, GetRepuesto(Constants.Piezas.Pieza.EscobillaTrasera), anios: 1),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(17, GetRepuesto(Constants.Piezas.Pieza.CorreaDistribucion), kilometros: 60000, anios: 5),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(18, GetRepuesto(Constants.Piezas.Pieza.TensorDistribucion), kilometros: 60000, anios: 5),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(19, GetRepuesto(Constants.Piezas.Pieza.BombaAgua), kilometros: 60000, anios: 5),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(20, GetRepuesto(Constants.Piezas.Pieza.CorreaAccesorios), kilometros: 60000, anios: 5),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(21, GetRepuesto(Constants.Piezas.Pieza.AmortiguadoresDelanteros), kilometros: 80000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(22, GetRepuesto(Constants.Piezas.Pieza.AmortiguadoresTraseros), kilometros: 80000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(23, GetRepuesto(Constants.Fluidos.Fluido.ATF), kilometros: 60000, anios: 4),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(24, GetRepuesto(Constants.Fluidos.Fluido.AceiteCajaManual), kilometros: 80000),
                datosEntidadBuilder.BuildPeriodicidadMantenimiento(25, GetRepuesto(Constants.Fluidos.Fluido.DireccionHidraulica), kilometros: 60000, anios: 3)
            ];
        }

        private DatosRepuesto GetRepuesto(string nombreTarget)
        {
            return fixtureRepuesto.GetRepuestos().Single(r => r.TargetMantenimiento.Nombre == nombreTarget);
        }
    }
}
