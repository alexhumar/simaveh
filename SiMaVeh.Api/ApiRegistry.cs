using Lamar;
using SiMaVeh.Api.Contrato;
using SiMaVeh.Api.Contrato.Interfaces;

namespace SiMaVeh.Api
{
    public class ApiRegistry : ServiceRegistry
    {
        public ApiRegistry()
        {
            //Singleton: el contrato se genera una sola vez a partir del modelo EDM y de las rutas registradas.
            //Sus dependencias propias tambien son singleton (no tienen estado por pedido).
            For<IGeneradorContratoOpenApi>().Use<GeneradorContratoOpenApi>().Singleton();
            For<IDescriptorSeguridadContrato>().Use<DescriptorSeguridadContrato>().Singleton();
            For<IDescriptorContratoAutenticacion>().Use<DescriptorContratoAutenticacion>().Singleton();
            For<IDescriptorContratoProximosMantenimientos>().Use<DescriptorContratoProximosMantenimientos>().Singleton();
            For<IDescriptorReglasValidacion>().Use<DescriptorReglasValidacion>().Singleton();

            Scan(s =>
            {
                s.TheCallingAssembly();
                s.WithDefaultConventions();
            });
        }
    }
}
