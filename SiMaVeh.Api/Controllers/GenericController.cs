using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Controllers.Parametrization.Interfaces;
using SiMaVeh.Api.ErrorManagement;
using SiMaVeh.Api.ErrorManagement.Interfaces;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.BusinessLogic.Entities.Interfaces;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Generic Controller
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="parameters"></param>
    /// <param name="repository"></param>
    public class GenericController<TBe, TBeId>(IControllerParameter parameters, IRepository<TBe, TBeId> repository) : ODataController where TBe : DomainMember<TBeId>
    {
        /// <summary>
        /// repository
        /// </summary>
        protected readonly IRepository<TBe, TBeId> repository = repository;

        /// <summary>
        /// relatedEntityChanger
        /// </summary>
        protected readonly IODataRelatedEntityChanger relatedEntityChanger = parameters.RelatedEntityChanger;

        /// <summary>
        /// relatedEntityAdder
        /// </summary>
        protected readonly IODataRelatedEntityAdder relatedEntityAdder = parameters.RelatedEntityAdder;

        /// <summary>
        /// relatedEntityRemover
        /// </summary>
        protected readonly IODataRelatedEntityRemover relatedEntityRemover = parameters.RelatedEntityRemover;

        /// <summary>
        /// entityTypeGetter
        /// </summary>
        protected readonly IEntityTypeGetter entityTypeGetter = parameters.EntityTypeGetter;

        /// <summary>
        /// errorsBuilder
        /// </summary>
        protected readonly IErrorsBuilder errorsBuilder = parameters.ErrorsBuilder;

        /// <summary>
        /// validadorEntidades
        /// </summary>
        protected readonly IValidadorEntidades validadorEntidades = parameters.ValidadorEntidades;

        /// <summary>
        /// verificadorBorrado
        /// </summary>
        protected readonly IVerificadorBorrado verificadorBorrado = parameters.VerificadorBorrado;

        /// <summary>
        /// aplicadorEnlaces
        /// </summary>
        protected readonly IAplicadorEnlaces aplicadorEnlaces = parameters.AplicadorEnlaces;

        /// <summary>
        /// Respuesta de una operacion de $ref. Un 400 de los ayudantes de relaciones siempre es un enlace invalido
        /// (ausente, mal formado o de otro tipo de entidad), y se responde con ese mensaje.
        /// </summary>
        /// <param name="httpStatusCode"></param>
        protected IActionResult ResultFromHttpStatusCode(HttpStatusCode httpStatusCode)
        {
            return httpStatusCode switch
            {
                HttpStatusCode.BadRequest => BadRequest(new[] { MensajesApi.EnlaceInvalido }),
                HttpStatusCode.NoContent => NoContent(),
                HttpStatusCode.NotFound => NotFound(),
                HttpStatusCode.NotImplemented => StatusCode((int)HttpStatusCode.NotImplemented),
                HttpStatusCode.InternalServerError => StatusCode((int)HttpStatusCode.InternalServerError),
                _ => Ok(),
            };
        }


        /// <summary>
        /// Busca la entidad por key y devuelve el valor seleccionado, o NotFound si la entidad no existe.
        /// </summary>
        /// <typeparam name="TProp"></typeparam>
        /// <param name="key"></param>
        /// <param name="selector">Propiedad (o navegacion) de la entidad a devolver</param>
        /// <returns>Ok con el valor seleccionado, o NotFound</returns>
        protected async Task<IActionResult> ObtenerPropiedad<TProp>(TBeId key, Func<TBe, TProp> selector)
        {
            var entity = await repository.FindAsync(key);

            return entity == null ? NotFound() : Ok(selector(entity));
        }

        /// <summary>
        /// Asigna las relaciones que llegaron en el cuerpo (Navegacion@odata.bind) y valida la entidad resultante, sin
        /// guardar: las reglas que dependen de una relacion recien se pueden controlar con la relacion asignada.
        /// </summary>
        /// <param name="entidad">Entidad nueva o existente, con los valores del cuerpo ya aplicados.</param>
        /// <param name="validarSiempre">Validar aunque no haya enlaces (PUT y PATCH: la validacion automatica no ve las
        /// relaciones que la entidad ya tenia).</param>
        /// <returns>Un 400 con los mensajes, o null si se puede guardar.</returns>
        protected async Task<IActionResult> AsignarEnlacesYValidarAsync<T>(T entidad, bool validarSiempre) where T : class
        {
            var errores = await aplicadorEnlaces.AplicarAsync(entidad);
            if (errores.Count == 0 && (validarSiempre || aplicadorEnlaces.HayEnlaces))
            {
                errores = await validadorEntidades.ValidarSegunTipoAsync(entidad);
            }

            return errores.Count > 0 ? BadRequest(errores) : null;
        }

        /// <summary>
        /// Alta de un hijo ya vinculado a su padre (POST /Set(key)/Navegacion), en un solo guardado.
        /// </summary>
        /// <remarks>
        /// El padre se busca con los filtros de propiedad: si no es de la cuenta, 404. Asi un hijo nunca queda sin
        /// dueno, que es lo que pasaria con un alta suelta seguida de un $ref. Las demas relaciones del hijo pueden venir en
        /// el cuerpo (Navegacion@odata.bind); la del padre la fija la ruta.
        /// </remarks>
        /// <param name="key">Clave del padre.</param>
        /// <param name="hijo">Entidad a crear (validada por FluentValidation).</param>
        /// <param name="vincular">Metodo de relacion del dominio que agrega el hijo al padre.</param>
        protected async Task<IActionResult> CrearDesdePadreAsync<THijo>(TBeId key, THijo hijo, Action<TBe, THijo> vincular)
            where THijo : class
        {
            if (!ModelState.IsValid || hijo == null)
            {
                return BadRequest(errorsBuilder.BuildErrors(ModelState));
            }

            var padre = await repository.FindAsync(key);
            if (padre == null)
            {
                return NotFound();
            }

            var errores = await aplicadorEnlaces.AplicarAsync(hijo);
            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            vincular(padre, hijo);

            errores = await validadorEntidades.ValidarSegunTipoAsync(hijo);
            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            await repository.SaveChangesAsync();

            return Created(hijo);
        }

        /// <summary>
        /// Obtiene todas las entidades, sin filtrar
        /// </summary>
        /// <returns>Lista de entidades</returns>
        /// <response code="200"></response>
        [EnableQuery(PageSize = ODataQueryConstants.PageSize)]
        public virtual IQueryable<TBe> Get()
        {
            return repository.GetQueryable();
        }

        /// <summary>
        /// Obtiene una entidad dado su key
        /// </summary>
        /// <param name="key">Key</param>
        /// <returns>Una entidad o null</returns>
        /// <response code="200"></response>
        [EnableQuery]
        public virtual async Task<SingleResult<TBe>> Get([FromODataUri] TBeId key)
        {
            IList<TBe> result = [];

            var entity = await repository.FindAsync(key);

            if (entity != null)
            {
                result.Add(entity);
            }

            return SingleResult.Create(result.AsQueryable());
        }

        /// <summary>
        /// Crea una entidad, con las relaciones simples que vengan en el cuerpo (Navegacion@odata.bind), en un solo guardado.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>Entidad creada</returns>
        /// <response code="201"></response>
        public virtual async Task<IActionResult> Post([FromBody] TBe entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(errorsBuilder.BuildErrors(ModelState));
            }

            if (await AsignarEnlacesYValidarAsync(entity, validarSiempre: false) is IActionResult rechazo)
            {
                return rechazo;
            }

            await repository.AddAsync(entity);

            return Created(entity);
        }

        /// <summary>
        /// Reemplaza los valores de una entidad existente y asigna las relaciones del cuerpo; valida la entidad resultante
        /// (con las relaciones que ya tenia) antes de guardar.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        /// <returns>Entidad actualizada</returns>
        /// <response code="204"></response>
        public virtual async Task<IActionResult> Put([FromODataUri] TBeId key, [FromBody] TBe entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(errorsBuilder.BuildErrors(ModelState));
            }

            if (!key.Equals(entity.Id))
            {
                return BadRequest(new[] { MensajesApi.ClaveNoCoincide });
            }

            var existente = await repository.ReemplazarValoresAsync(entity);
            if (existente == null)
            {
                return NotFound();
            }

            if (await AsignarEnlacesYValidarAsync(existente, validarSiempre: true) is IActionResult rechazo)
            {
                return rechazo;
            }

            await repository.SaveChangesAsync();

            return Updated(existente);
        }

        /// <summary>
        /// Actualiza una entidad existente
        /// </summary>
        /// <remarks>
        /// La validacion automatica ve el Delta, no la entidad: se valida la entidad resultante (con las relaciones del
        /// cuerpo ya asignadas) antes de guardar. Si no es valida, no se guarda nada (el contexto es del pedido y se descarta).
        /// </remarks>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        /// <returns>Entidad actualizada</returns>
        /// <response code="204"></response>
        public virtual async Task<IActionResult> Patch([FromODataUri] TBeId key, [FromBody] Delta<TBe> entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(errorsBuilder.BuildErrors(ModelState));
            }

            if (entity.GetChangedPropertyNames().Contains(nameof(DomainMember<>.Id)))
            {
                return BadRequest(new[] { MensajesApi.ClaveNoModificable });
            }

            var existingEntity = await repository.FindAsync(key);
            if (existingEntity == null)
            {
                return NotFound();
            }

            entity.Patch(existingEntity);

            if (await AsignarEnlacesYValidarAsync(existingEntity, validarSiempre: true) is IActionResult rechazo)
            {
                return rechazo;
            }

            await repository.SaveChangesAsync();

            return Updated(existingEntity);
        }

        /// <summary>
        /// Borra una entidad existente
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Sin return</returns>
        /// <response code="204"></response>
        public virtual async Task<IActionResult> Delete([FromODataUri] TBeId key)
        {
            var entity = await repository.FindAsync(key);
            if (entity == null)
            {
                return NotFound();
            }

            //Algo referenciado no se borra: se responde que lo bloquea (decision del 2026-12-26).
            var relaciones = await verificadorBorrado.RelacionesQueImpidenBorrarAsync(entity);
            if (relaciones.Count > 0)
            {
                //La lista se escribe sin pasar por el formateador de OData, que la envolveria en { "value": [...] }.
                return new ResultadoErrores(StatusCodes.Status409Conflict, [string.Format(MensajesApi.BorradoConRelaciones, NombresEntidades.Listar(relaciones))]);
            }

            await repository.RemoveAsync(entity);

            return NoContent();
        }

        /// <summary>
        /// Borra la referencia a la entidad, dependiendo del navigationProperty
        /// </summary>
        /// <param name="key"></param>
        /// <param name="navigationProperty"></param>
        /// <returns></returns>
        public virtual Task<IActionResult> DeleteRef([FromODataUri] TBeId key, string navigationProperty)
        {
            return Task.FromResult<IActionResult>(StatusCode((int)HttpStatusCode.NotImplemented));
        }

        /// <summary>
        /// Borra la referencia de un elemento en una coleccion determinada.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="relatedKey"></param>
        /// <param name="navigationProperty"></param>
        /// <returns></returns>
        public virtual Task<IActionResult> DeleteRef([FromODataUri] TBeId key, [FromODataUri] string relatedKey, string navigationProperty)
        {
            return Task.FromResult<IActionResult>(StatusCode((int)HttpStatusCode.NotImplemented));
        }
    }
}