using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Aceite.FixtureGetters
{
    /// <summary>
    /// Fixture getter de aceites
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class AceiteFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder) : IFixtureGetter<DatosAceite>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosAceite> Get()
        {
            return
            [
                datosEntidadBuilder.BuildAceite(21, "Aceite de motor 0W-16", "Aceite de motor SAE 0W-16.", 0, 16),
                datosEntidadBuilder.BuildAceite(22, "Aceite de motor 0W-20", "Aceite de motor SAE 0W-20.", 0, 20),
                datosEntidadBuilder.BuildAceite(23, "Aceite de motor 0W-30", "Aceite de motor SAE 0W-30.", 0, 30),
                datosEntidadBuilder.BuildAceite(24, "Aceite de motor 0W-40", "Aceite de motor SAE 0W-40.", 0, 40),
                datosEntidadBuilder.BuildAceite(25, "Aceite de motor 5W-20", "Aceite de motor SAE 5W-20.", 5, 20),
                datosEntidadBuilder.BuildAceite(26, "Aceite de motor 5W-30", "Aceite de motor SAE 5W-30.", 5, 30),
                datosEntidadBuilder.BuildAceite(27, "Aceite de motor 5W-40", "Aceite de motor SAE 5W-40.", 5, 40),
                datosEntidadBuilder.BuildAceite(28, "Aceite de motor 10W-30", "Aceite de motor SAE 10W-30.", 10, 30),
                datosEntidadBuilder.BuildAceite(29, "Aceite de motor 10W-40", "Aceite de motor SAE 10W-40.", 10, 40),
                datosEntidadBuilder.BuildAceite(30, "Aceite de motor 15W-40", "Aceite de motor SAE 15W-40.", 15, 40),
                datosEntidadBuilder.BuildAceite(31, "Aceite de motor 20W-50", "Aceite de motor SAE 20W-50.", 20, 50),
                datosEntidadBuilder.BuildAceite(32, "Aceite de motor 25W-60", "Aceite de motor SAE 25W-60.", 25, 60),
                datosEntidadBuilder.BuildAceite(33, "Aceite de transmisión 75W-80", "Aceite de transmisión SAE 75W-80.", 75, 80),
                datosEntidadBuilder.BuildAceite(34, "Aceite de transmisión 75W-90", "Aceite de transmisión SAE 75W-90.", 75, 90),
                datosEntidadBuilder.BuildAceite(35, "Aceite de transmisión 80W-90", "Aceite de transmisión SAE 80W-90.", 80, 90)
            ];
        }
    }
}
