using SiMaVeh.DataAccess.Extensions;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Repository
{
    /// <summary>
    /// Implementacion de IRepository sobre EF Core.
    /// </summary>
    /// <typeparam name="TBe"></typeparam>
    /// <typeparam name="TBeId"></typeparam>
    /// <param name="context"></param>
    public class Repository<TBe, TBeId>(SiMaVehContext context) : IRepository<TBe, TBeId> where TBe : DomainMember<TBeId>
    {
        private readonly SiMaVehContext context = context;

        /// <inheritdoc/>
        public async Task<int> AddAsync(TBe element)
        {
            context.Set<TBe>().Add(element);

            return await SaveChangesAsync();
        }

        /// <inheritdoc/>
        public IQueryable<TBe> GetQueryable()
        {
            return context.Set<TBe>();
        }

        /// <inheritdoc/>
        public async Task<TBe> FindAsync(TBeId key)
        {
            //Consulta (no DbSet.FindAsync) para que siempre apliquen los filtros globales de propiedad.
            return await context.Set<TBe>().BuscarPorClaveAsync(key);
        }

        /// <inheritdoc/>
        public async Task<int> RemoveAsync(TBe element)
        {
            context.Set<TBe>().Remove(element);

            return await SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateAsync(TBe element)
        {
            if (await ReemplazarValoresAsync(element) == null)
            {
                return false;
            }

            await SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<TBe> ReemplazarValoresAsync(TBe element)
        {
            var entity = await FindAsync(element.Id);
            if (entity != null)
            {
                context.Entry(entity).CurrentValues.SetValues(element);
            }

            return entity;
        }

        /// <inheritdoc/>
        public Task<int> SaveChangesAsync()
        {
            return context.SaveChangesAsync();
        }
    }
}
