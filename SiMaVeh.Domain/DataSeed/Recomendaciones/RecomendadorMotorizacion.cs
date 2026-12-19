using SiMaVeh.Domain.DataSeed.Constants.Fluidos;
using SiMaVeh.Domain.DataSeed.Constants.Piezas;
using SiMaVeh.Domain.DataSeed.Fixtures.FuenteEnergia.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.TipoFuenteEnergia.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces;
using System.Collections.Generic;
using System.Linq;
using FuenteEnergiaNombre = SiMaVeh.Domain.DataSeed.Constants.FuentesEnergia.FuenteEnergia;
using TipoFuenteEnergiaNombre = SiMaVeh.Domain.DataSeed.Constants.TiposFuenteEnergia.TipoFuenteEnergia;

namespace SiMaVeh.Domain.DataSeed.Recomendaciones
{
    /// <summary>
    /// Recomendaciones de los modelos del seed segun su motorizacion
    /// </summary>
    /// <remarks>
    /// La correa de distribucion no se recomienda: muchos motores usan cadena y el aviso seria falso.
    /// </remarks>
    /// <param name="fixtureFuenteEnergia"></param>
    /// <param name="fixtureRepuesto"></param>
    /// <param name="tipoFuenteEnergiaFixtureGetter"></param>
    public class RecomendadorMotorizacion(IFixtureFuenteEnergia fixtureFuenteEnergia,
        IFixtureRepuesto fixtureRepuesto,
        ITipoFuenteEnergiaFixtureGetter tipoFuenteEnergiaFixtureGetter) : IRecomendadorMotorizacion
    {
        private static readonly string[] repuestosComunes =
        [
            Pieza.FiltroHabitaculo, Fluido.LiquidoFrenos, Pieza.PastillasDelanteras, Pieza.Bateria, Pieza.EscobillasDelanteras
        ];

        private static readonly string[] repuestosCombustion =
        [
            Fluido.AceiteMotor, Pieza.FiltroAceite, Pieza.FiltroAire, Pieza.FiltroCombustible, Fluido.Refrigerante
        ];

        private static readonly string[] naftas =
        [
            FuenteEnergiaNombre.NaftaSuper, FuenteEnergiaNombre.Infinia, FuenteEnergiaNombre.Quantium, FuenteEnergiaNombre.VPowerNafta,
            FuenteEnergiaNombre.SuperNoventaYCinco, FuenteEnergiaNombre.PremiumNoventaYSiete, FuenteEnergiaNombre.PumaSuper, FuenteEnergiaNombre.MaxPremium
        ];

        //Solo los premium: el gasoil comun no es apto para los motores modernos.
        private static readonly string[] dieselPremium =
        [
            FuenteEnergiaNombre.InfiniaDiesel, FuenteEnergiaNombre.QuantiumDiesel, FuenteEnergiaNombre.VPowerDiesel,
            FuenteEnergiaNombre.GasoilDiezS, FuenteEnergiaNombre.IonPumaDiesel
        ];

        private static readonly string[] cargasElectricas =
        [
            FuenteEnergiaNombre.CargaElectricaConvencional, FuenteEnergiaNombre.CargaElectricaSemiRapida, FuenteEnergiaNombre.CargaElectricaRapida
        ];

        /// <summary>
        /// Tipo de fuente de energia principal
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        public DatosEntidad GetTipoFuenteEnergia(Motorizacion motorizacion)
        {
            return tipoFuenteEnergiaFixtureGetter.FindByNombre(motorizacion switch
            {
                Motorizacion.Electrico => TipoFuenteEnergiaNombre.Electricidad,
                Motorizacion.GNC => TipoFuenteEnergiaNombre.GasNatural,
                _ => TipoFuenteEnergiaNombre.Petroleo
            });
        }

        /// <summary>
        /// Combustibles y cargas electricas recomendadas
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        public IReadOnlyCollection<DatosFuenteEnergia> GetFuentesEnergia(Motorizacion motorizacion)
        {
            string[] nombres = motorizacion switch
            {
                Motorizacion.Diesel => dieselPremium,
                Motorizacion.Electrico => cargasElectricas,
                //Los vehiculos a GNC tambien funcionan con nafta.
                Motorizacion.GNC => [FuenteEnergiaNombre.GNC, .. naftas],
                Motorizacion.HibridoEnchufable => [.. naftas, .. cargasElectricas],
                _ => naftas
            };

            return [.. fixtureFuenteEnergia.GetFuentesEnergia().Where(f => nombres.Contains(f.Nombre))];
        }

        /// <summary>
        /// Repuestos genericos recomendados
        /// </summary>
        /// <param name="motorizacion"></param>
        /// <returns></returns>
        public IReadOnlyCollection<DatosRepuesto> GetRepuestos(Motorizacion motorizacion)
        {
            string[] nombres = motorizacion switch
            {
                Motorizacion.Electrico => repuestosComunes,
                Motorizacion.Diesel => [.. repuestosComunes, .. repuestosCombustion],
                _ => [.. repuestosComunes, .. repuestosCombustion, Pieza.Bujias]
            };

            return [.. fixtureRepuesto.GetRepuestos().Where(r => nombres.Contains(r.TargetMantenimiento.Nombre))];
        }
    }
}
