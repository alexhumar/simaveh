using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Fluido.FixtureGetters
{
    /// <summary>
    /// Fixture getter de fluidos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class FluidoFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder) : IFixtureGetter<DatosEntidad>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosEntidad> Get()
        {
            return
            [
                datosEntidadBuilder.Build(1, Constants.Fluidos.Fluido.AceiteMotor, "Aceite de motor, con la viscosidad que indica el manual del vehículo."),
                datosEntidadBuilder.Build(2, Constants.Fluidos.Fluido.Refrigerante, "Líquido refrigerante del motor."),
                datosEntidadBuilder.Build(3, Constants.Fluidos.Fluido.LiquidoFrenos, "Líquido de frenos, del tipo que indica el manual del vehículo."),
                datosEntidadBuilder.Build(4, Constants.Fluidos.Fluido.LiquidoFrenosDOT3, "Líquido de frenos DOT 3."),
                datosEntidadBuilder.Build(5, Constants.Fluidos.Fluido.LiquidoFrenosDOT4, "Líquido de frenos DOT 4."),
                datosEntidadBuilder.Build(6, Constants.Fluidos.Fluido.LiquidoFrenosDOT51, "Líquido de frenos DOT 5.1."),
                datosEntidadBuilder.Build(7, Constants.Fluidos.Fluido.ATF, "Fluido de transmisión automática."),
                datosEntidadBuilder.Build(8, Constants.Fluidos.Fluido.AceiteCajaManual, "Aceite de caja manual, con la viscosidad que indica el manual del vehículo."),
                datosEntidadBuilder.Build(9, Constants.Fluidos.Fluido.DireccionHidraulica, "Fluido de dirección hidráulica."),
                datosEntidadBuilder.Build(10, Constants.Fluidos.Fluido.AdBlue, "Solución de urea para motores diésel con sistema SCR."),
                datosEntidadBuilder.Build(11, Constants.Fluidos.Fluido.Lavaparabrisas, "Líquido lavaparabrisas.")
            ];
        }
    }
}
