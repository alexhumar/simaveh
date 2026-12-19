using SiMaVeh.Domain.DataSeed.Constants.DivisionesPais;
using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Partido.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Provincia.Interfaces;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Partido.FixtureGetters.Uruguay
{
    /// <summary>
    /// Fixture getter de partidos de Uruguay: uno por departamento, con su mismo nombre
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="provinciaFixtureGetter"></param>
    public class PartidoUruguayFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IProvinciaFixtureGetter provinciaFixtureGetter) : PartidoFixtureGetter(datosEntidadBuilder, provinciaFixtureGetter)
    {
        /// <summary>
        /// Initialize
        /// </summary>
        protected override void Initialize()
        {
            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Artigas).Id,
            [
                datosEntidadBuilder.Build(530, ProvinciaUruguay.Artigas)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Canelones).Id,
            [
                datosEntidadBuilder.Build(531, ProvinciaUruguay.Canelones)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.CerroLargo).Id,
            [
                datosEntidadBuilder.Build(532, ProvinciaUruguay.CerroLargo)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Colonia).Id,
            [
                datosEntidadBuilder.Build(533, ProvinciaUruguay.Colonia)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Durazno).Id,
            [
                datosEntidadBuilder.Build(534, ProvinciaUruguay.Durazno)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Flores).Id,
            [
                datosEntidadBuilder.Build(535, ProvinciaUruguay.Flores)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Florida).Id,
            [
                datosEntidadBuilder.Build(536, ProvinciaUruguay.Florida)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Lavalleja).Id,
            [
                datosEntidadBuilder.Build(537, ProvinciaUruguay.Lavalleja)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Maldonado).Id,
            [
                datosEntidadBuilder.Build(538, ProvinciaUruguay.Maldonado)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Montevideo).Id,
            [
                datosEntidadBuilder.Build(539, ProvinciaUruguay.Montevideo)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Paysandú).Id,
            [
                datosEntidadBuilder.Build(540, ProvinciaUruguay.Paysandú)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.RioNegro).Id,
            [
                datosEntidadBuilder.Build(541, ProvinciaUruguay.RioNegro)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Rivera).Id,
            [
                datosEntidadBuilder.Build(542, ProvinciaUruguay.Rivera)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Rocha).Id,
            [
                datosEntidadBuilder.Build(543, ProvinciaUruguay.Rocha)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Salto).Id,
            [
                datosEntidadBuilder.Build(544, ProvinciaUruguay.Salto)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.SanJose).Id,
            [
                datosEntidadBuilder.Build(545, ProvinciaUruguay.SanJose)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Soriano).Id,
            [
                datosEntidadBuilder.Build(546, ProvinciaUruguay.Soriano)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.Tacuarembó).Id,
            [
                datosEntidadBuilder.Build(547, ProvinciaUruguay.Tacuarembó)
            ]);

            partidos.Add(provinciaFixtureGetter.FindByNombre(ProvinciaUruguay.TreintaYTres).Id,
            [
                datosEntidadBuilder.Build(548, ProvinciaUruguay.TreintaYTres)
            ]);
        }
    }
}
