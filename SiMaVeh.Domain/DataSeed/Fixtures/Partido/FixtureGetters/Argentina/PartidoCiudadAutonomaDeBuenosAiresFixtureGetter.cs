using SiMaVeh.Domain.DataSeed.Constants.DivisionesPais;
using SiMaVeh.Domain.DataSeed.Constants.SubdivisionesPais;
using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Partido.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Provincia.Interfaces;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Partido.FixtureGetters.Argentina
{
    /// <summary>
    /// Fixture getter de partidos de la Ciudad Autónoma de Buenos Aires: sus comunas
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="provinciaFixtureGetter"></param>
    public class PartidoCiudadAutonomaDeBuenosAiresFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IProvinciaFixtureGetter provinciaFixtureGetter) : PartidoFixtureGetter(datosEntidadBuilder, provinciaFixtureGetter)
    {
        /// <summary>
        /// Initialize
        /// </summary>
        protected override void Initialize()
        {
            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaArgentina.CiudadAutonomaDeBuenosAires).Id,
            [
                datosEntidadBuilder.Build(515, PartidoCiudadAutonomaDeBuenosAires.Comuna1),
                datosEntidadBuilder.Build(516, PartidoCiudadAutonomaDeBuenosAires.Comuna2),
                datosEntidadBuilder.Build(517, PartidoCiudadAutonomaDeBuenosAires.Comuna3),
                datosEntidadBuilder.Build(518, PartidoCiudadAutonomaDeBuenosAires.Comuna4),
                datosEntidadBuilder.Build(519, PartidoCiudadAutonomaDeBuenosAires.Comuna5),
                datosEntidadBuilder.Build(520, PartidoCiudadAutonomaDeBuenosAires.Comuna6),
                datosEntidadBuilder.Build(521, PartidoCiudadAutonomaDeBuenosAires.Comuna7),
                datosEntidadBuilder.Build(522, PartidoCiudadAutonomaDeBuenosAires.Comuna8),
                datosEntidadBuilder.Build(523, PartidoCiudadAutonomaDeBuenosAires.Comuna9),
                datosEntidadBuilder.Build(524, PartidoCiudadAutonomaDeBuenosAires.Comuna10),
                datosEntidadBuilder.Build(525, PartidoCiudadAutonomaDeBuenosAires.Comuna11),
                datosEntidadBuilder.Build(526, PartidoCiudadAutonomaDeBuenosAires.Comuna12),
                datosEntidadBuilder.Build(527, PartidoCiudadAutonomaDeBuenosAires.Comuna13),
                datosEntidadBuilder.Build(528, PartidoCiudadAutonomaDeBuenosAires.Comuna14),
                datosEntidadBuilder.Build(529, PartidoCiudadAutonomaDeBuenosAires.Comuna15)
            ]);
        }
    }
}
