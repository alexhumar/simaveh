using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Controllers.Parametrization.Interfaces;
using SiMaVeh.DataAccess.Model.Interfaces;
using System.Linq;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System;
using System.Net;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Usuarios Controller
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="parameters"></param>
    /// <param name="repository"></param>
    public class UsuariosController(IControllerParameter parameters, IRepository<Usuario, long> repository, IAlcanceDatos alcance)
        : GenericController<Usuario, long>(parameters, repository)
    {
        /// <summary>
        /// Lista los Usuarios: un Usuario solo se ve a si mismo (Persona no tiene filtro global; el acceso por clave
        /// lo controla FiltroPropiedadEntidades).
        /// </summary>
        [EnableQuery(PageSize = ODataQueryConstants.PageSize)]
        public override IQueryable<Usuario> Get()
        {
            var usuarios = base.Get();

            return alcance.SinRestriccion ? usuarios : usuarios.Where(u => u.Id == alcance.UsuarioId);
        }

        /// <summary>
        /// Crea un telefono ya vinculado al Usuario (POST /Usuarios(key)/Telefonos).
        /// </summary>
        public Task<IActionResult> PostToTelefonos([FromODataUri] long key, [FromBody] Telefono telefono) =>
            CrearDesdePadreAsync(key, telefono, (usuario, nuevo) => usuario.Agregar(nuevo));


        #region properties

        /// <summary>
        /// Obtiene el apellido del usuario
        /// </summary>
        /// <returns>Apellido del usuario</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetApellido([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Apellido);
        }

        /// <summary>
        /// Obtiene el nombre del usuario
        /// </summary>
        /// <returns>Nombre del usuario</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetNombre([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Nombre);
        }

        /// <summary>
        /// Obtiene el numero de documento del usuario
        /// </summary>
        /// <returns>Numero de documento del usuario</returns>
        /// <response code="200"></response>
        public async Task<IActionResult> GetNumeroDocumento([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.NumeroDocumento);
        }

        /// <summary>
        /// Obtiene los telefonos del usuario
        /// </summary>
        /// <returns>Telefonos del usuario</returns>
        /// <response code="200"></response>
        [EnableQuery(PageSize = ODataQueryConstants.PageSize)]
        public async Task<IActionResult> GetTelefonos([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Telefonos);
        }

        /// <summary>
        /// Obtiene el tipo de documento del usuario
        /// </summary>
        /// <returns>Tipo de documento del usuario</returns>
        /// <response code="200"></response>
        [EnableQuery]
        public async Task<IActionResult> GetTipoDocumento([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.TipoDocumento);
        }

        /// <summary>
        /// Obtiene los vehiculos del usuario
        /// </summary>
        /// <returns>Vehiculos del usuario</returns>
        /// <response code="200"></response>
        [EnableQuery(PageSize = ODataQueryConstants.PageSize)]
        public async Task<IActionResult> GetVehiculos([FromODataUri] long key)
        {
            return await ObtenerPropiedad(key, entity => entity.Vehiculos);
        }

        /// <summary>
        /// Asocia un vehiculo existente en la coleccion de vehiculos del usuario.
        /// O asocia un telefono existente en la coleccion de telefonos del usuario.
        /// O modifica el tipo documento asociado al usuario.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="navigationProperty"></param>
        /// <param name="link"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpConstants.Post, HttpConstants.Put)]
        public async Task<IActionResult> CreateRef([FromODataUri] long key, string navigationProperty, [FromBody] Uri link)
        {
            var resultado = HttpStatusCode.NotImplemented;
            var vehiculoCollectionName = entityTypeGetter.GetCollectionNameAsString<Vehiculo, long>();
            var tipoDocumentoTypeName = entityTypeGetter.GetTypeAsString<TipoDocumento, long>();
            var telefonoCollectionName = entityTypeGetter.GetCollectionNameAsString<Telefono, long>();

            if (navigationProperty.Equals(vehiculoCollectionName))
            {
                resultado = await relatedEntityAdder.TryAddRelatedEntityAsync<Usuario, long, Vehiculo, long>(Request, key, link);
            }
            else if (navigationProperty.Equals(telefonoCollectionName))
            {
                resultado = await relatedEntityAdder.TryAddRelatedEntityAsync<Persona, long, Telefono, long>(Request, key, link);
            }
            else if (navigationProperty.Equals(tipoDocumentoTypeName))
            {
                resultado = await relatedEntityChanger.TryChangeRelatedEntityAsync<Persona, long, TipoDocumento, long>(Request, key, link);
            }

            return ResultFromHttpStatusCode(resultado);
        }

        #endregion
    }
}