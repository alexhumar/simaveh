using Lamar;
using SiMaVeh.Api.Contrato;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Model.Interfaces;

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
            //Singleton: guarda en cache como se asigna cada relacion (lo usan el contrato y los cuerpos de cada pedido).
            For<IResolutorRelaciones>().Use<ResolutorRelaciones>().Singleton();

            Scan(s =>
            {
                s.TheCallingAssembly();
                s.WithDefaultConventions();
            });
        }
    }
}
