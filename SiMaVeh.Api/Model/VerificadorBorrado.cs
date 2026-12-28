using Microsoft.EntityFrameworkCore;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Busca, a partir del modelo de EF, las relaciones 1:N con datos que impiden borrar una entidad.
    /// </summary>
    /// <remarks>
    /// Regla (decision del 2026-12-26): borrar algo referenciado se rechaza siempre. Se verifica antes de borrar para
    /// explicar el motivo, y para que el resultado no dependa de lo que este cargado en memoria. Si algo se escapa (por
    /// ejemplo, un alta concurrente), lo rechaza la base (ver ConvencionBorradoRestringido).
    /// <list type="bullet">
    /// <item>Cuentan las claves foraneas hacia el tipo de la entidad o hacia sus ancestros (un Automovil es un Vehiculo),
    /// salvo las de cascada: tablas N:M, que se quitan solas, y herencia TPT.</item>
    /// <item>Se ignoran los filtros de propiedad: tambien cuentan los datos de otros usuarios. Solo se informa el tipo.</item>
    /// <item>Un Usuario vinculado a una cuenta tampoco se borra (la cuenta esta en el contexto de Identity, sin clave foranea).</item>
    /// </list>
    /// </remarks>
    public class VerificadorBorrado(SiMaVehContext contexto, SiMaVehIdentidadContext identidad) : IVerificadorBorrado
    {
        private static readonly MethodInfo ExisteGenerico =
            typeof(VerificadorBorrado).GetMethod(nameof(ExisteAsync), BindingFlags.NonPublic | BindingFlags.Instance);

        /// <inheritdoc/>
        public async Task<IReadOnlyList<Type>> RelacionesQueImpidenBorrarAsync(object entidad)
        {
            var entrada = contexto.Entry(entidad);
            var clave = entrada.Metadata.FindPrimaryKey().Properties.Single();
            var valor = entrada.Property(clave.Name).CurrentValue;
            var relaciones = new List<Type>();

            var clavesForaneas = entrada.Metadata.GetAllBaseTypesInclusive()
                .SelectMany(t => t.GetDeclaredReferencingForeignKeys())
                .Where(fk => fk.DeleteBehavior != DeleteBehavior.Cascade);

            foreach (var claveForanea in clavesForaneas)
            {
                var dependiente = claveForanea.DeclaringEntityType.ClrType;
                var propiedad = claveForanea.Properties.Single();
                var existe = (Task<bool>)ExisteGenerico.MakeGenericMethod(dependiente)
                    .Invoke(this, [propiedad.Name, propiedad.ClrType, valor]);

                if (!relaciones.Contains(dependiente) && await existe)
                {
                    relaciones.Add(dependiente);
                }
            }

            if (entidad is Usuario usuario && await identidad.Users.AnyAsync(c => c.UsuarioId == usuario.Id))
            {
                relaciones.Add(typeof(Cuenta));
            }

            return relaciones;
        }

        private Task<bool> ExisteAsync<TDependiente>(string propiedad, Type tipoPropiedad, object valor) where TDependiente : class
        {
            //d => EF.Property<T>(d, propiedad) == valor
            var parametro = Expression.Parameter(typeof(TDependiente), "d");
            var leida = Expression.Call(typeof(EF), nameof(EF.Property), [tipoPropiedad], parametro, Expression.Constant(propiedad));
            var condicion = Expression.Equal(leida, Expression.Constant(valor, tipoPropiedad));

            return contexto.Set<TDependiente>().IgnoreQueryFilters().AnyAsync(Expression.Lambda<Func<TDependiente, bool>>(condicion, parametro));
        }
    }
}
