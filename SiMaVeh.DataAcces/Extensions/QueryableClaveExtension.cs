using Microsoft.EntityFrameworkCore;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Extensions
{
    /// <summary>
    /// Busqueda por clave con una consulta, en lugar de DbSet.FindAsync.
    /// </summary>
    /// <remarks>
    /// FindAsync devuelve primero las entidades ya trackeadas por el contexto, sin aplicar los filtros globales:
    /// una entidad ajena cargada antes en el mismo pedido se colaria. La consulta siempre aplica los filtros.
    /// </remarks>
    public static class QueryableClaveExtension
    {
        /// <summary>
        /// Primera entidad con esa clave (o null), aplicando los filtros globales.
        /// </summary>
        public static Task<TBe> BuscarPorClaveAsync<TBe, TBeId>(this IQueryable<TBe> consulta, TBeId clave)
            where TBe : DomainMember<TBeId>
        {
            //La clave va en un objeto contenedor para que EF la parametrice (con una constante la incrustaria en el SQL).
            var contenedor = new ContenedorClave<TBeId>(clave);
            var entidad = Expression.Parameter(typeof(TBe), "e");
            var igualdad = Expression.Equal(
                Expression.Property(entidad, nameof(DomainMember<TBeId>.Id)),
                Expression.Property(Expression.Constant(contenedor), nameof(ContenedorClave<TBeId>.Valor)));

            return consulta.FirstOrDefaultAsync(Expression.Lambda<Func<TBe, bool>>(igualdad, entidad));
        }

        private sealed record ContenedorClave<T>(T Valor);
    }
}
