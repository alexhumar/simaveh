using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Test.Model
{
    /// <summary>
    /// Filtros globales de propiedad (ConfiguradorFiltrosPropiedad): un Usuario solo ve sus datos; sin restriccion, todo.
    /// </summary>
    /// <remarks>
    /// Escenario: dos Usuarios (Ana = 1, Beto = 2), cada uno con un automovil, un service en el mismo taller y un
    /// mantenimiento; telefonos de Ana, de Beto y de un reparador.
    /// </remarks>
    public sealed class FiltrosPropiedadTests : IDisposable
    {
        private const long Ana = 1, Beto = 2, ReparadorId = 3;
        private const long AutoAna = 10, AutoBeto = 20;
        private const long ServiceAna = 100, ServiceBeto = 200;
        private const long MantAna = 1000, MantBeto = 2000;
        private const long TelAna = 31, TelBeto = 32, TelReparador = 33;
        private const long Taller = 5;

        private readonly BaseDatosEnMemoria baseDatos = new();

        public FiltrosPropiedadTests()
        {
            var taller = new EntidadReparadora { Id = Taller, Nombre = "Taller" };
            var reparador = new Reparador { Id = ReparadorId, Nombre = "Rita", Apellido = "Reparadora", NumeroDocumento = "3" };
            reparador.Agregar(new Telefono { Id = TelReparador, Numero = "333" });

            foreach (var (usuarioId, autoId, serviceId, mantId, telId) in new[]
                { (Ana, AutoAna, ServiceAna, MantAna, TelAna), (Beto, AutoBeto, ServiceBeto, MantBeto, TelBeto) })
            {
                var usuario = new Usuario { Id = usuarioId, Nombre = $"U{usuarioId}", Apellido = "Prueba", NumeroDocumento = $"{usuarioId}" };
                usuario.Agregar(new Telefono { Id = telId, Numero = $"{telId}" });
                var auto = new Automovil { Id = autoId, Patente = $"P{autoId}" };
                auto.Cambiar(usuario);
                var service = new ServicioReparador { Id = serviceId };
                service.Cambiar((Vehiculo)auto).Cambiar(taller);
                new Mantenimiento { Id = mantId }.Cambiar(service);
                baseDatos.Contexto.Add(usuario);
            }
            baseDatos.Contexto.AddRange(taller, reparador);
            baseDatos.Contexto.SaveChanges();
        }

        public void Dispose() => baseDatos.Dispose();

        private T Leer<T>(Func<SiMaVehContext, T> consulta) =>
            baseDatos.EnNuevoScope(sp => consulta(sp.GetRequiredService<SiMaVehContext>()));

        private static long[] Ids<T>(IQueryable<T> consulta) where T : DomainMember<long> =>
            consulta.Select(e => e.Id).OrderBy(i => i).ToArray();

        [Fact]
        public void SinRestriccion_SeVeTodo()
        {
            Assert.Equal([AutoAna, AutoBeto], Leer(ctx => Ids(ctx.Automoviles)));
            Assert.Equal([ServiceAna, ServiceBeto], Leer(ctx => Ids(ctx.ServiciosReparadores)));
            Assert.Equal([MantAna, MantBeto], Leer(ctx => Ids(ctx.Mantenimientos)));
            Assert.Equal([TelAna, TelBeto, TelReparador], Leer(ctx => Ids(ctx.Telefonos)));
        }

        [Fact]
        public void ComoUsuario_SoloVeLoPropio()
        {
            baseDatos.Alcance.ComoUsuario(Ana);

            Assert.Equal([AutoAna], Leer(ctx => Ids(ctx.Automoviles)));
            Assert.Equal([ServiceAna], Leer(ctx => Ids(ctx.ServiciosReparadores)));
            Assert.Equal([MantAna], Leer(ctx => Ids(ctx.Mantenimientos)));
        }

        [Fact]
        public void ComoUsuario_VeSusTelefonosYLosDeReparadores_NoLosDeOtrosUsuarios()
        {
            baseDatos.Alcance.ComoUsuario(Ana);

            Assert.Equal([TelAna, TelReparador], Leer(ctx => Ids(ctx.Telefonos)));
        }

        [Fact]
        public void ComoUsuario_LasNavegacionesDesdeEntidadesCompartidasSeFiltran()
        {
            baseDatos.Alcance.ComoUsuario(Ana);

            //Lazy loading (como los getters de navegacion de la Api) y $expand (Include).
            Assert.Equal([ServiceAna], Leer(ctx => ctx.EntidadesReparadoras.Single(e => e.Id == Taller).ServiciosReparadores.Select(s => s.Id).ToArray()));
            Assert.Equal([ServiceAna], Leer(ctx => ctx.EntidadesReparadoras.Include(e => e.ServiciosReparadores).Single().ServiciosReparadores.Select(s => s.Id).ToArray()));
        }

        [Fact]
        public async Task ComoUsuario_LaBusquedaPorClaveNoEncuentraLoAjeno()
        {
            baseDatos.Alcance.ComoUsuario(Ana);

            var autos = baseDatos.Get<IRepository<Automovil, long>>();
            Assert.NotNull(await autos.FindAsync(AutoAna));
            Assert.Null(await autos.FindAsync(AutoBeto));

            var entidades = baseDatos.Get<IGenericEntityGetter>();
            Assert.Null(await entidades.TryGetEntity<ServicioReparador, long>(ServiceBeto));
            Assert.Null(await entidades.TryGetEntity<Mantenimiento, long>(MantBeto));
            Assert.NotNull(await entidades.TryGetEntity<Mantenimiento, long>(MantAna));
        }

        [Fact]
        public async Task LaBusquedaPorClave_NoDevuelveEntidadesAjenasYaTrackeadas()
        {
            //Sin restriccion se carga (y trackea) el auto de Beto; despues, como Ana, no tiene que aparecer.
            var contexto = baseDatos.Contexto;
            Assert.NotNull(await contexto.Automoviles.FindAsync(AutoBeto));
            baseDatos.Alcance.ComoUsuario(Ana);

            Assert.Null(await baseDatos.Get<IRepository<Automovil, long>>().FindAsync(AutoBeto));
        }

        [Fact]
        public void ComoUsuarioSinVinculo_NoVeDatosPropios()
        {
            baseDatos.Alcance.ComoUsuario(null);

            Assert.Empty(Leer(ctx => Ids(ctx.Automoviles)));
            Assert.Empty(Leer(ctx => Ids(ctx.ServiciosReparadores)));
            Assert.Equal([TelReparador], Leer(ctx => Ids(ctx.Telefonos)));
        }

        [Fact]
        public void ElFiltroSeEvaluaEnCadaConsulta_NoQuedaFijadoAlPrimerContexto()
        {
            //El modelo de EF se arma una vez por proceso: el filtro tiene que leer el alcance del contexto de cada consulta.
            baseDatos.Alcance.ComoUsuario(Ana);
            Assert.Equal([AutoAna], Leer(ctx => Ids(ctx.Automoviles)));

            baseDatos.Alcance.ComoUsuario(Beto);
            Assert.Equal([AutoBeto], Leer(ctx => Ids(ctx.Automoviles)));

            using var otraBase = new BaseDatosEnMemoria();
            otraBase.Alcance.ComoUsuario(999);
            Assert.Equal([AutoBeto], Leer(ctx => Ids(ctx.Automoviles)));
        }

        [Fact]
        public void ElAlcanceSeResuelvePorScope()
        {
            //Cada contexto toma el IAlcanceDatos de su scope (en la Api, el de la cuenta del pedido).
            var alcance = baseDatos.EnNuevoScope(sp => sp.GetRequiredService<IAlcanceDatos>());

            Assert.Same(baseDatos.Alcance, alcance);
        }
    }
}
