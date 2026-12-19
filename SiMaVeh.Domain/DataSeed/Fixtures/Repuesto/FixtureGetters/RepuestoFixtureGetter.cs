using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.FixtureGetters
{
    /// <summary>
    /// Fixture getter de repuestos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    /// <param name="fixtureFluido"></param>
    /// <param name="fixturePieza"></param>
    public class RepuestoFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter,
        IFixtureFluido fixtureFluido,
        IFixturePieza fixturePieza) : IFixtureGetter<DatosRepuesto>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosRepuesto> Get()
        {
            return
            [
                CrearGenerico(1, GetFluido(Constants.Fluidos.Fluido.AceiteMotor)),
                CrearGenerico(2, GetPieza(Constants.Piezas.Pieza.FiltroAceite)),
                CrearGenerico(3, GetPieza(Constants.Piezas.Pieza.FiltroAire)),
                CrearGenerico(4, GetPieza(Constants.Piezas.Pieza.FiltroCombustible)),
                CrearGenerico(5, GetPieza(Constants.Piezas.Pieza.FiltroHabitaculo)),
                CrearGenerico(6, GetPieza(Constants.Piezas.Pieza.Bujias)),
                CrearGenerico(7, GetFluido(Constants.Fluidos.Fluido.Refrigerante)),
                CrearGenerico(8, GetFluido(Constants.Fluidos.Fluido.LiquidoFrenos)),
                CrearGenerico(9, GetPieza(Constants.Piezas.Pieza.PastillasDelanteras)),
                CrearGenerico(10, GetPieza(Constants.Piezas.Pieza.PastillasTraseras)),
                CrearGenerico(11, GetPieza(Constants.Piezas.Pieza.DiscosDelanteros)),
                CrearGenerico(12, GetPieza(Constants.Piezas.Pieza.DiscosTraseros)),
                CrearGenerico(13, GetPieza(Constants.Piezas.Pieza.CintasFreno)),
                CrearGenerico(14, GetPieza(Constants.Piezas.Pieza.Bateria)),
                CrearGenerico(15, GetPieza(Constants.Piezas.Pieza.EscobillasDelanteras)),
                CrearGenerico(16, GetPieza(Constants.Piezas.Pieza.EscobillaTrasera)),
                CrearGenerico(17, GetPieza(Constants.Piezas.Pieza.CorreaDistribucion)),
                CrearGenerico(18, GetPieza(Constants.Piezas.Pieza.TensorDistribucion)),
                CrearGenerico(19, GetPieza(Constants.Piezas.Pieza.BombaAgua)),
                CrearGenerico(20, GetPieza(Constants.Piezas.Pieza.CorreaAccesorios)),
                CrearGenerico(21, GetPieza(Constants.Piezas.Pieza.AmortiguadoresDelanteros)),
                CrearGenerico(22, GetPieza(Constants.Piezas.Pieza.AmortiguadoresTraseros)),
                CrearGenerico(23, GetFluido(Constants.Fluidos.Fluido.ATF)),
                CrearGenerico(24, GetFluido(Constants.Fluidos.Fluido.AceiteCajaManual)),
                CrearGenerico(25, GetFluido(Constants.Fluidos.Fluido.DireccionHidraulica)),
                CrearGenerico(26, GetPieza(Constants.Piezas.Pieza.Embrague)),
                CrearGenerico(27, GetPieza(Constants.Piezas.Pieza.BujiasPrecalentamiento)),
                CrearGenerico(28, GetPieza(Constants.Piezas.Pieza.LamparasFaros)),
                CrearGenerico(29, GetFluido(Constants.Fluidos.Fluido.AdBlue)),
                CrearGenerico(30, GetFluido(Constants.Fluidos.Fluido.Lavaparabrisas))
            ];
        }

        private DatosRepuesto CrearGenerico(long id, DatosEntidadBase<long> targetMantenimiento)
        {
            var marcaNoEspecificada = marcaFixtureGetter.FindByNombre(Constants.Marcas.Marca.NoEspecificada);

            return datosEntidadBuilder.BuildRepuesto(id, $"{targetMantenimiento.Nombre} (genérico)", marcaNoEspecificada, targetMantenimiento);
        }

        private DatosEntidad GetFluido(string nombre)
        {
            return fixtureFluido.GetFluidos().Single(f => f.Nombre == nombre);
        }

        private DatosPieza GetPieza(string nombre)
        {
            return fixturePieza.GetPiezas().Single(p => p.Nombre == nombre);
        }
    }
}
