using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Controllers.Parametrization.Interfaces;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System;
using System.Net;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Automoviles Controller
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="parameters"></param>
    /// <param name="repository"></param>
    public class AutomovilesController(IControllerParameter parameters, IRepository<Automovil, long> repository, IAsignadorPropietario asignadorPropietario)
        : GenericController<Automovil, long>(parameters, repository)
    {
        /// <summary>
        /// Crea un automovil. Si lo crea un Usuario, queda a su nombre (no puede crearlo para otro).
        /// </summary>
        public override async Task<IActionResult> Post([FromBody] Automovil entity)
        {
            if (entity != null)
            {
                var asignacion = await asignadorPropietario.AsignarAsync(entity);
                if (!asignacion.EsExitosa)
                {
                    return BadRequest(asignacion.Errores);
                }
            }

            return await base.Post(entity);
        }

        /// <summary>
        /// Crea un service ya vinculado al automovil (POST /Automoviles(key)/ServiciosReparadores).
        /// </summary>
        public Task<IActionResult> PostToServiciosReparadores([FromODataUri] long key, [FromBody] ServicioReparador servicio) =>
            CrearDesdePadreAsync(key, servicio, (automovil, nuevo) => automovil.Agregar(nuevo));


        #region properties

        /// <summary>
        /// Obtiene el anio de fabricacion del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Anio de fabricacion del automovil</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetAnioFabricacion([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.AnioFabricacion);
        }

        /// <summary>
        /// Obtiene el codigo de color de pintura del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Codigo de color de pintura del automovil</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetCodigoColorPintura([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.CodigoColorPintura);
        }

        /// <summary>
        /// Obtiene el kilometraje del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Kilometraje del automovil</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetKilometraje([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Kilometraje);
        }

        /// <summary>
        /// Obtiene el Modelo del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Modelo del automovil</returns>
        /// <response code="200"></response>
        [EnableQuery]
        public async Task<IActionResult> GetModelo([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.ModeloVehiculo);
        }

        /// <summary>
        /// Obtiene el numero de chasis del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Numero de chasis del automovil</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetNumeroChasis([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.NumeroChasis);
        }

        /// <summary>
        /// Obtiene la patente del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Patente del automovil</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetPatente([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Patente);
        }

        /// <summary>
        /// Obtiene los servicios reparadores del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Servicios reparadores del automovil</returns>
        /// <response code="200"></response>
        [EnableQuery(PageSize = ODataQueryConstants.PageSize)]
        public async Task<IActionResult> GetServiciosReparadores([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.ServiciosReparadores);
        }

        /// <summary>
        /// Obtiene el usuario del automovil
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Usuario del automovil</returns>
        /// <response code="200"></response>
        [EnableQuery]
        public async Task<IActionResult> GetUsuario([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Usuario);
        }

        /// <summary>
        /// Asocia un servicio reparador existente en la coleccion de servicios reparadores del automovil.
        /// O modifica el modelo vehiculo asociado al automovil.
        /// O modifica el usuario asociado al automovil.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="navigationProperty"></param>
        /// <param name="link"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpConstants.Post, HttpConstants.Put)]
        public async Task<IActionResult> CreateRef([FromODataUri] long key, string navigationProperty, [FromBody] Uri link)
        {
            var resultado = HttpStatusCode.NotImplemented;
            var servicioReparadorCollectionName = entityTypeGetter.GetCollectionNameAsString<ServicioReparador, long>();
            var modeloVehiculoTypeName = entityTypeGetter.GetTypeAsString<ModeloVehiculo, long>();
            var usuarioTypeName = entityTypeGetter.GetTypeAsString<Usuario, long>();

            if (navigationProperty.Equals(servicioReparadorCollectionName))
            {
                resultado = await relatedEntityAdder.TryAddRelatedEntityAsync<Vehiculo, long, ServicioReparador, long>(Request, key, link);
            }
            else if (navigationProperty.Equals(modeloVehiculoTypeName))
            {
                resultado = await relatedEntityChanger.TryChangeRelatedEntityAsync<Vehiculo, long, ModeloVehiculo, long>(Request, key, link);
            }
            else if (navigationProperty.Equals(usuarioTypeName))
            {
                resultado = await relatedEntityChanger.TryChangeRelatedEntityAsync<Vehiculo, long, Usuario, long>(Request, key, link);
            }

            return ResultFromHttpStatusCode(resultado);
        }

        #endregion
    }
}