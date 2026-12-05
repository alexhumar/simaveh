using Microsoft.EntityFrameworkCore;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Constants;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Reglas de propiedad complementarias a los filtros globales (ver <see cref="IVerificadorPropiedad"/>).
    /// </summary>
    public class VerificadorPropiedad(
        IAlcanceDatos alcance,
        IRepository<Telefono, long> telefonos,
        IUriParser uriParser) : IVerificadorPropiedad
    {
        /// <inheritdoc/>
        public bool PuedeAccederAUsuario(long usuarioId) => alcance.SinRestriccion || usuarioId == alcance.UsuarioId;

        /// <inheritdoc/>
        public async Task<bool> PuedeModificarTelefonoAsync(long telefonoId)
        {
            if (alcance.SinRestriccion)
            {
                return true;
            }

            //La consulta aplica el filtro global: un telefono de otro usuario ni aparece.
            return await telefonos.GetQueryable()
                .Where(t => t.Id == telefonoId)
                .Select(t => t.Persona is Usuario && t.Persona.Id == alcance.UsuarioId)
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public bool PuedeReferenciarPersona(Uri enlace)
        {
            if (alcance.SinRestriccion)
            {
                return true;
            }

            return enlace != null
                && uriParser.GetEntitySetFromRelatedEntityUri(enlace) == EntitySet.Usuario
                && uriParser.GetKeyFromRelatedEntityUri<long>(enlace) == alcance.UsuarioId;
        }

        /// <inheritdoc/>
        public long ClaveDelEnlace(Uri enlace) => uriParser.GetKeyFromRelatedEntityUri<long>(enlace);
    }
}
