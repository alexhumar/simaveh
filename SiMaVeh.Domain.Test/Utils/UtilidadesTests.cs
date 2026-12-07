using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Utils;

namespace SiMaVeh.Domain.Test.Utils
{
    public class UtilidadesTests
    {
        [Fact]
        public void EnumUtils_GetValues_DevuelveTodosLosValoresEnOrden()
        {
            Assert.Equal(
                [TipoAirbagLateral.NoPosee, TipoAirbagLateral.Lateral, TipoAirbagLateral.Cortina, TipoAirbagLateral.Ambos],
                EnumUtils.GetValues<TipoAirbagLateral>());
        }
    }
}
