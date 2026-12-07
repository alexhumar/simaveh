using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using SiMaVeh.Api.Constants;
using SiMaVeh.Domain.BusinessLogic.Entities.Interfaces;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Construye el modelo EDM de OData: un entity set por entidad concreta, con sus opciones de consulta.
    /// Se construye una sola vez, al iniciar (Program), y se registra como singleton.
    /// </summary>
    /// <param name="entityTypeGetter">Nombres de los entity sets.</param>
    public class SiMaVehODataModelBuilder(IEntityTypeGetter entityTypeGetter)
    {
        private readonly IEntityTypeGetter entityTypeGetter = entityTypeGetter;

        public IEdmModel GetEdmModel()
        {
            //OrderBy es para que me permita ordenar incluso si estoy accediendo por navigation property.
            //El Expand choca con el Page parametrizado: si a .Page() se le pasan parametros, un GET con $expand da error.
            //Por eso .Page() va sin parametros (habilita $top y $skip) y el tamanio de pagina lo fija cada action del
            //controller con [EnableQuery(PageSize = ODataQueryConstants.PageSize)].

            //Las clases abstractas no las declaro mediante EntitySet. Unicamente a las clases derivadas.
            //Pero si necesitan opciones de consulta: OData valida $top, $count, etc. de una navegacion de coleccion con
            //el tipo declarado (ej. Usuarios(k)/Vehiculos es una coleccion de Vehiculo). Sin ellas, $top queda en 0.

            var builder = new ODataConventionModelBuilder();

            Registrar<Aceite, long>(builder, conExpand: false);
            Registrar<Automovil, long>(builder);

            //NOTA: para acceder a la propiedad Marcas de CategoriaMarca, la invocacion es: CategoriasMarca([Id])/Marcas,
            //y, debido al Expand, se puede acceder asi: CategoriasMarca([Id])?$expand=Marcas
            Registrar<CategoriaMarca, long>(builder);
            Registrar<Direccion, long>(builder);
            Registrar<EntidadReparadora, long>(builder);
            Registrar<EquipamientoAirbags, string>(builder, conExpand: false);
            Registrar<Fluido, long>(builder, conExpand: false);
            Registrar<FuenteEnergia, long>(builder);
            Registrar<GrupoModelo, long>(builder);
            Registrar<Kit, long>(builder);
            Registrar<Localidad, long>(builder);
            Registrar<Mantenimiento, long>(builder);
            Registrar<Marca, long>(builder);
            Registrar<ModeloVehiculo, long>(builder);
            Registrar<Moneda, string>(builder, conExpand: false);
            Registrar<Neumatico, long>(builder);
            Registrar<Pais, long>(builder);
            Registrar<Partido, long>(builder);
            Registrar<PeriodicidadMantenimiento, long>(builder);
            Registrar<Pieza, long>(builder);
            Registrar<PresionNeumatico, long>(builder);
            Registrar<Provincia, long>(builder);
            RegistrarAbstracta<Recambio>(builder);
            Registrar<Reparador, long>(builder);
            Registrar<Repuesto, long>(builder);
            Registrar<ServicioReparador, long>(builder);
            Registrar<Telefono, long>(builder);
            Registrar<TipoCambio, long>(builder);
            Registrar<TipoDocumento, long>(builder, conExpand: false);
            Registrar<TipoEntidadReparadora, long>(builder, conExpand: false);
            Registrar<TipoFuenteEnergia, long>(builder, conExpand: false);
            Registrar<TipoTelefono, long>(builder, conExpand: false);
            Registrar<UbicacionPieza, string>(builder, conExpand: false);
            Registrar<Usuario, long>(builder);
            RegistrarAbstracta<Vehiculo>(builder);
            RegistrarAbstracta<Persona>(builder);
            RegistrarAbstracta<TargetMantenimiento>(builder, conExpand: false);

            return builder.GetEdmModel();
        }

        /// <summary>
        /// Declara un tipo abstracto (sin EntitySet) con las opciones de consulta comunes, para las navegaciones
        /// que lo tienen como tipo declarado.
        /// </summary>
        /// <typeparam name="TBe"></typeparam>
        /// <param name="builder"></param>
        /// <param name="conExpand">Si se habilita $expand (hasta ODataQueryConstants.MaxDepthNav niveles)</param>
        private static void RegistrarAbstracta<TBe>(ODataConventionModelBuilder builder, bool conExpand = true) where TBe : class
        {
            HabilitarConsultas(builder.EntityType<TBe>().Abstract(), conExpand);
        }

        /// <summary>
        /// Habilita $count, $filter, $orderby, paginado y $select, mas $expand cuando corresponde.
        /// </summary>
        private static void HabilitarConsultas<TBe>(EntityTypeConfiguration<TBe> entityType, bool conExpand) where TBe : class
        {
            entityType
                .Count()
                .Filter()
                .OrderBy()
                .Page()
                .Select();

            if (conExpand)
            {
                entityType.Expand(ODataQueryConstants.MaxDepthNav);
            }
        }

        /// <summary>
        /// Declara el EntitySet de la entidad y habilita las opciones de consulta comunes
        /// ($count, $filter, $orderby, paginado y $select, mas $expand cuando corresponde).
        /// </summary>
        /// <typeparam name="TBe"></typeparam>
        /// <typeparam name="TBeId"></typeparam>
        /// <param name="builder"></param>
        /// <param name="conExpand">Si se habilita $expand (hasta ODataQueryConstants.MaxDepthNav niveles)</param>
        private void Registrar<TBe, TBeId>(ODataConventionModelBuilder builder, bool conExpand = true) where TBe : DomainMember<TBeId>
        {
            builder.EntitySet<TBe>(entityTypeGetter.GetCollectionNameAsString<TBe, TBeId>());
            HabilitarConsultas(builder.EntityType<TBe>(), conExpand);
        }
    }
}
