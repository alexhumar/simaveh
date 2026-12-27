using SiMaVeh.Api.ErrorManagement.Interfaces;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.Domain.BusinessLogic.Entities.Interfaces;

namespace SiMaVeh.Api.Controllers.Parametrization.Interfaces
{
    /// <summary>
    /// Interface IControllerParameter
    /// </summary>
    public interface IControllerParameter
    {
        /// <summary>
        /// RelatedEntityChanger
        /// </summary>
        IODataRelatedEntityChanger RelatedEntityChanger { get; }

        /// <summary>
        /// RelatedEntityAdder
        /// </summary>
        IODataRelatedEntityAdder RelatedEntityAdder { get; }

        /// <summary>
        /// RelatedEntityRemover
        /// </summary>
        IODataRelatedEntityRemover RelatedEntityRemover { get; }

        /// <summary>
        /// RelatedEntityGetter
        /// </summary>
        IEntityTypeGetter EntityTypeGetter { get; }

        /// <summary>
        /// ErrorsBuilder
        /// </summary>
        IErrorsBuilder ErrorsBuilder { get; }

        /// <summary>
        /// Validacion de la entidad resultante de un alta o una edicion.
        /// </summary>
        IValidadorEntidades ValidadorEntidades { get; }

        /// <summary>
        /// VerificadorBorrado
        /// </summary>
        IVerificadorBorrado VerificadorBorrado { get; }

        /// <summary>
        /// Asignacion de las relaciones que llegan en el cuerpo (Navegacion@odata.bind).
        /// </summary>
        IAplicadorEnlaces AplicadorEnlaces { get; }
    }
}