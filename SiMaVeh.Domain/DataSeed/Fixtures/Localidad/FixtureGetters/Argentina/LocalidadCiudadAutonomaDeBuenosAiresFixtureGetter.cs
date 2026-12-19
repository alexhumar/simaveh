using SiMaVeh.Domain.DataSeed.Constants.SubdivisionesPais;
using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Localidad.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Partido.Interfaces;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Localidad.FixtureGetters.Argentina
{
    /// <summary>
    /// Fixture getter de localidades de la Ciudad Autónoma de Buenos Aires: sus barrios
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="partidoFixtureGetter"></param>
    public class LocalidadCiudadAutonomaDeBuenosAiresFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IPartidoFixtureGetter partidoFixtureGetter) : LocalidadFixtureGetter(datosEntidadBuilder, partidoFixtureGetter)
    {
        /// <summary>
        /// Initialize
        /// </summary>
        protected override void Initialize()
        {
            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna1).Id,
            [
                datosEntidadBuilder.Build(4285, "Constitución"),
                datosEntidadBuilder.Build(4286, "Monserrat"),
                datosEntidadBuilder.Build(4287, "Puerto Madero"),
                datosEntidadBuilder.Build(4288, "Retiro"),
                datosEntidadBuilder.Build(4289, "San Nicolás"),
                datosEntidadBuilder.Build(4290, "San Telmo")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna2).Id,
            [
                datosEntidadBuilder.Build(4291, "Recoleta")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna3).Id,
            [
                datosEntidadBuilder.Build(4292, "Balvanera"),
                datosEntidadBuilder.Build(4293, "San Cristóbal")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna4).Id,
            [
                datosEntidadBuilder.Build(4294, "Barracas"),
                datosEntidadBuilder.Build(4295, "La Boca"),
                datosEntidadBuilder.Build(4296, "Nueva Pompeya"),
                datosEntidadBuilder.Build(4297, "Parque Patricios")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna5).Id,
            [
                datosEntidadBuilder.Build(4298, "Almagro"),
                datosEntidadBuilder.Build(4299, "Boedo")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna6).Id,
            [
                datosEntidadBuilder.Build(4300, "Caballito")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna7).Id,
            [
                datosEntidadBuilder.Build(4301, "Flores"),
                datosEntidadBuilder.Build(4302, "Parque Chacabuco")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna8).Id,
            [
                datosEntidadBuilder.Build(4303, "Villa Lugano"),
                datosEntidadBuilder.Build(4304, "Villa Riachuelo"),
                datosEntidadBuilder.Build(4305, "Villa Soldati")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna9).Id,
            [
                datosEntidadBuilder.Build(4306, "Liniers"),
                datosEntidadBuilder.Build(4307, "Mataderos"),
                datosEntidadBuilder.Build(4308, "Parque Avellaneda")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna10).Id,
            [
                datosEntidadBuilder.Build(4309, "Floresta"),
                datosEntidadBuilder.Build(4310, "Monte Castro"),
                datosEntidadBuilder.Build(4311, "Vélez Sarsfield"),
                datosEntidadBuilder.Build(4312, "Versalles"),
                datosEntidadBuilder.Build(4313, "Villa Luro"),
                datosEntidadBuilder.Build(4314, "Villa Real")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna11).Id,
            [
                datosEntidadBuilder.Build(4315, "Villa del Parque"),
                datosEntidadBuilder.Build(4316, "Villa Devoto"),
                datosEntidadBuilder.Build(4317, "Villa General Mitre"),
                datosEntidadBuilder.Build(4318, "Villa Santa Rita")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna12).Id,
            [
                datosEntidadBuilder.Build(4319, "Coghlan"),
                datosEntidadBuilder.Build(4320, "Saavedra"),
                datosEntidadBuilder.Build(4321, "Villa Pueyrredón"),
                datosEntidadBuilder.Build(4322, "Villa Urquiza")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna13).Id,
            [
                datosEntidadBuilder.Build(4323, "Belgrano"),
                datosEntidadBuilder.Build(4324, "Colegiales"),
                datosEntidadBuilder.Build(4325, "Nuñez")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna14).Id,
            [
                datosEntidadBuilder.Build(4326, "Palermo")
            ]);

            localidades.Add(partidoFixtureGetter.FindByNombre(PartidoCiudadAutonomaDeBuenosAires.Comuna15).Id,
            [
                datosEntidadBuilder.Build(4327, "Agronomía"),
                datosEntidadBuilder.Build(4328, "Chacarita"),
                datosEntidadBuilder.Build(4329, "La Paternal"),
                datosEntidadBuilder.Build(4330, "Parque Chas"),
                datosEntidadBuilder.Build(4331, "Villa Crespo"),
                datosEntidadBuilder.Build(4332, "Villa Ortúzar")
            ]);
        }
    }
}
