using Microsoft.Extensions.DependencyInjection;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;

namespace SiMaVeh.DataAccess.Test.Model
{
    /// <summary>
    /// Al guardar, cada servicio reparador nuevo o modificado lleva su kilometraje al vehiculo (solo sube).
    /// Cada caso modifica en un scope y verifica en otro, como dos pedidos distintos.
    /// </summary>
    /// <remarks>
    /// Escenario: Ana (1) con el auto A (1.000 km) y el auto B (100 km); el servicio S del auto A tiene 900 km.
    /// </remarks>
    public sealed class SincronizadorKilometrajeTests : IDisposable
    {
        private const long Ana = 1, AutoA = 10, AutoB = 20, ServicioS = 100;

        private readonly BaseDatosEnMemoria baseDatos = new();

        public SincronizadorKilometrajeTests()
        {
            var usuario = new Usuario { Id = Ana, Nombre = "Ana", Apellido = "Prueba", NumeroDocumento = "1" };
            var autoA = new Automovil { Id = AutoA, Patente = "A", Kilometraje = 1000 };
            var autoB = new Automovil { Id = AutoB, Patente = "B", Kilometraje = 100 };
            autoA.Cambiar(usuario);
            autoB.Cambiar(usuario);
            new ServicioReparador { Id = ServicioS, KilometrajeVehiculo = 900 }.Cambiar((Vehiculo)autoA);
            baseDatos.Contexto.Add(usuario);
            baseDatos.Contexto.SaveChanges();
        }

        public void Dispose() => baseDatos.Dispose();

        private void Modificar(Action<SiMaVehContext> cambio) => baseDatos.EnNuevoScope(sp =>
        {
            var ctx = sp.GetRequiredService<SiMaVehContext>();
            cambio(ctx);
            return ctx.SaveChanges();
        });

        private decimal Kilometraje(long autoId) =>
            baseDatos.EnNuevoScope(sp => sp.GetRequiredService<SiMaVehContext>().Automoviles.Single(a => a.Id == autoId).Kilometraje);

        private static ServicioReparador NuevoServicio(SiMaVehContext ctx, long autoId, decimal kilometraje)
        {
            var servicio = new ServicioReparador { KilometrajeVehiculo = kilometraje };
            servicio.Cambiar((Vehiculo)ctx.Automoviles.Single(a => a.Id == autoId));
            ctx.Add(servicio);
            return servicio;
        }

        [Fact]
        public void SeResuelveDelContenedor()
        {
            Assert.IsType<SincronizadorKilometraje>(baseDatos.Get<ISincronizadorKilometraje>());
        }

        [Fact]
        public void AltaConMasKilometros_SubeElDelVehiculo()
        {
            Modificar(ctx => NuevoServicio(ctx, AutoA, 3000));

            Assert.Equal(3000, Kilometraje(AutoA));
        }

        [Fact]
        public void AltaConMenosKilometros_NoBajaElDelVehiculo()
        {
            Modificar(ctx => NuevoServicio(ctx, AutoA, 500));

            Assert.Equal(1000, Kilometraje(AutoA));
        }

        [Fact]
        public void EditarElKilometrajeDelServicio_SubeElDelVehiculo()
        {
            //El vehiculo del servicio no esta cargado: se obtiene por lazy loading al guardar.
            Modificar(ctx => ctx.ServiciosReparadores.Single(s => s.Id == ServicioS).KilometrajeVehiculo = 8000);

            Assert.Equal(8000, Kilometraje(AutoA));
        }

        [Fact]
        public void CambiarElServicioDeVehiculo_SubeElDelNuevo()
        {
            Modificar(ctx => ctx.ServiciosReparadores.Single(s => s.Id == ServicioS).Cambiar((Vehiculo)ctx.Automoviles.Single(a => a.Id == AutoB)));

            Assert.Equal(900, Kilometraje(AutoB));
            Assert.Equal(1000, Kilometraje(AutoA));
        }

        [Fact]
        public void EditarAManoElKilometrajeDelVehiculo_PuedeQuedarDebajoDeSusServicios()
        {
            //Para corregir errores de carga: el servicio no se modifica, asi que no vuelve a subirlo.
            Modificar(ctx => ctx.Automoviles.Single(a => a.Id == AutoA).Kilometraje = 10);

            Assert.Equal(10, Kilometraje(AutoA));
        }

        [Fact]
        public void ComoUsuario_SubeElDeSuVehiculo()
        {
            baseDatos.Alcance.ComoUsuario(Ana);

            Modificar(ctx => NuevoServicio(ctx, AutoB, 2500));

            Assert.Equal(2500, Kilometraje(AutoB));
        }

        [Fact]
        public void ServicioSinVehiculo_NoFalla()
        {
            Modificar(ctx => ctx.Add(new ServicioReparador { KilometrajeVehiculo = 99999 }));

            Assert.Equal(1000, Kilometraje(AutoA));
            Assert.Equal(100, Kilometraje(AutoB));
        }
    }
}
