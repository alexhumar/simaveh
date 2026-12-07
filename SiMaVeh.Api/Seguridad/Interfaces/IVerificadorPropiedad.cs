using System;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Reglas de propiedad que los filtros globales de EF no cubren (los aplica <see cref="FiltroPropiedadEntidades"/>).
    /// Para el administrador y los procesos internos, todo esta permitido.
    /// </summary>
    public interface IVerificadorPropiedad
    {
        /// <summary>
        /// Un Usuario solo accede a su propio Usuario del dominio (Persona no tiene filtro global).
        /// </summary>
        bool PuedeAccederAUsuario(long usuarioId);

        /// <summary>
        /// Un Usuario solo modifica sus telefonos: los de los reparadores los ve, pero son de solo lectura.
        /// </summary>
        Task<bool> PuedeModificarTelefonoAsync(long telefonoId);

        /// <summary>
        /// Al asignar una relacion ($ref) que apunta a una persona (dueno de un vehiculo, persona de un telefono),
        /// un Usuario solo puede apuntarse a si mismo.
        /// </summary>
        bool PuedeReferenciarPersona(Uri enlace);

        /// <summary>
        /// Clave numerica de la entidad de tipo <typeparamref name="TBe"/> a la que apunta un enlace de $ref.
        /// </summary>
        /// <returns>Si el enlace es valido (bien formado, con clave y de ese tipo).</returns>
        bool TryClaveDelEnlace<TBe>(Uri enlace, out long clave);
    }
}
