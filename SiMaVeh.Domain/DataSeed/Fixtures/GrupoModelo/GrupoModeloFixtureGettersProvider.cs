using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo
{
    /// <summary>
    /// Provider de fixture getters de grupos de modelos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : IGrupoModeloFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de grupos de modelos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosGrupoModelo>> GetFixtureGetters()
        {
            return
            [
                new GrupoModeloAudiFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloBaicFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloBMWFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloBYDFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloChanganFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloCheryFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloChevroletFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloChryslerFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloCitroenFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloDFSKFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloDodgeFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloDongfengFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloDSFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloFIATFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloFordFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloFotonFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloGeelyFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloGreatWallFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloHavalFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloHondaFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloHyundaiFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloIKAFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloIvecoFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloJACFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloJeepFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloJetourFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloJMEVFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloKiaFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloLeapmotorFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloLynkCoFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloMercedesBenzFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloMGFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloMiniFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloMitsubishiFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloNissanFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloOmodaFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloPeugeotFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloRAMFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloRenaultFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloSubaruFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloSuzukiFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloToyotaFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloVolkswagenFixtureGetter(datosEntidadBuilder, marcaFixtureGetter),
                new GrupoModeloVolvoFixtureGetter(datosEntidadBuilder, marcaFixtureGetter)
            ];
        }
    }
}
