using Microsoft.AspNetCore.Http;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Asigna los enlaces del cuerpo que leyo <see cref="DeserializadorCuerpos"/> (ver <see cref="IAplicadorEnlaces"/>).
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>La entidad relacionada se busca con los filtros de propiedad: si es ajena, no existe para la cuenta.</item>
    /// <item>Un enlace a una persona (el dueno de un automovil, la persona de un telefono) tiene que ser al propio Usuario,
    /// como en el $ref (<see cref="IVerificadorPropiedad.PuedeReferenciarPersona"/>).</item>
    /// <item>Un enlace inexistente o ajeno responde lo mismo: no se revela si el registro existe.</item>
    /// </list>
    /// </remarks>
    /// <param name="httpContextAccessor"></param>
    /// <param name="resolutor"></param>
    /// <param name="uriParser"></param>
    /// <param name="entityGetter"></param>
    /// <param name="verificadorPropiedad"></param>
    public class AplicadorEnlaces(IHttpContextAccessor httpContextAccessor,
        IResolutorRelaciones resolutor,
        IUriParser uriParser,
        IGenericEntityGetter entityGetter,
        IVerificadorPropiedad verificadorPropiedad) : IAplicadorEnlaces
    {
        /// <summary>
        /// Clave de <see cref="HttpContext.Items"/> donde el deserializador deja los enlaces del cuerpo.
        /// </summary>
        public const string ClaveEnlaces = "SiMaVeh.EnlacesCuerpo";

        private static readonly MethodInfo AplicarGenerico =
            typeof(AplicadorEnlaces).GetMethod(nameof(AplicarEnlaceAsync), BindingFlags.NonPublic | BindingFlags.Instance);

        private IReadOnlyList<EnlaceCuerpo> Enlaces =>
            httpContextAccessor.HttpContext?.Items[ClaveEnlaces] as IReadOnlyList<EnlaceCuerpo> ?? [];

        /// <inheritdoc/>
        public bool HayEnlaces => Enlaces.Count > 0;

        /// <inheritdoc/>
        public async Task<IReadOnlyList<string>> AplicarAsync<TBe>(TBe entidad) where TBe : class
        {
            ArgumentNullException.ThrowIfNull(entidad);

            var errores = new List<string>();
            foreach (var enlace in Enlaces)
            {
                var cambio = resolutor.Resolver(typeof(TBe), enlace.Navegacion);
                var error = cambio == null
                    ? string.Format(MensajesApi.RelacionNoAsignable, enlace.Navegacion)
                    : await (Task<string>)AplicarGenerico.MakeGenericMethod(cambio.TipoRelacionado, cambio.TipoClave)
                        .Invoke(this, [entidad, enlace, cambio]);

                if (error != null)
                {
                    errores.Add(error);
                }
            }

            return errores;
        }

        private async Task<string> AplicarEnlaceAsync<TRelacionada, TClave>(object entidad, EnlaceCuerpo enlace, CambioRelacion cambio)
            where TRelacionada : DomainMember<TClave>
        {
            if (!uriParser.TryParsearEnlace<TRelacionada, TClave>(enlace.Enlace, out var clave))
            {
                return string.Format(MensajesApi.EnlaceCuerpoInvalido, enlace.Navegacion);
            }

            var aPersona = typeof(TRelacionada) == typeof(Persona) || typeof(TRelacionada) == typeof(Usuario);
            var relacionada = aPersona && !verificadorPropiedad.PuedeReferenciarPersona(enlace.Enlace)
                ? null
                : await entityGetter.TryGetEntity<TRelacionada, TClave>(clave);
            if (relacionada == null)
            {
                return string.Format(MensajesApi.EnlaceCuerpoInexistente, enlace.Navegacion);
            }

            cambio.Cambiar(entidad, relacionada);
            return null;
        }
    }
}
