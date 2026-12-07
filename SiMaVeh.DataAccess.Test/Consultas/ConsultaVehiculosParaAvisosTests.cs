using Microsoft.Extensions.DependencyInjection;
using SiMaVeh.DataAccess.Consultas;
using SiMaVeh.DataAccess.Consultas.Interfaces;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.Test.Consultas
{
    /// <summary>
    /// ConsultaVehiculosParaAvisos: respeta los filtros de propiedad y trae cargado todo lo que usa el calculo.
    /// </summary>
    /// <remarks>
    /// Escenario: Ana (1) con un automovil cuyo modelo recomienda un filtro, y un service donde se reemplazo un kit de
    /// distribucion (correa y tensor); Beto (2) con otro automovil.
    /// </remarks>
    public sealed class ConsultaVehiculosParaAvisosTests : IDisposable
    {
        private const long Ana = 1, Beto = 2;
        private const long AutoAna = 10, AutoBeto = 20;
        private const long Filtro = 100, Correa = 101, Tensor = 102, KitDistribucion = 110;

        private readonly BaseDatosEnMemoria baseDatos = new();

        public ConsultaVehiculosParaAvisosTests()
        {
            var modelo = new ModeloVehiculo { Id = 1, Version = "1.6" };
            var filtro = new Repuesto { Id = Filtro, CodigoIdentificador = "F" };
            var correa = new Repuesto { Id = Correa, CodigoIdentificador = "C" };
            var tensor = new Repuesto { Id = Tensor, CodigoIdentificador = "T" };
            modelo.Agregar(filtro);
            new PeriodicidadMantenimiento { Id = 1, Kilometros = 10000, EsDefault = true }.Cambiar(filtro);
            new PeriodicidadMantenimiento { Id = 2, Kilometros = 60000, EsDefault = true }.Cambiar(correa);
            var kit = new Kit { Id = KitDistribucion, Nombre = "Distribucion" };
            kit.Agregar(correa);
            kit.Agregar(tensor);

            foreach (var (usuarioId, autoId) in new[] { (Ana, AutoAna), (Beto, AutoBeto) })
            {
                var usuario = new Usuario { Id = usuarioId, Nombre = $"U{usuarioId}", Apellido = "Prueba", NumeroDocumento = $"{usuarioId}" };
                var auto = new Automovil { Id = autoId, Patente = $"P{autoId}", AnioFabricacion = 2020 };
                auto.Cambiar(usuario).Cambiar(modelo);
                baseDatos.Contexto.Add(usuario);
            }

            var service = new ServicioReparador { Id = 1000, FechaInicio = new DateTime(2026, 1, 1), FechaFin = new DateTime(2026, 1, 1), KilometrajeVehiculo = 40000 };
            service.Cambiar((Vehiculo)baseDatos.Contexto.Automoviles.Local.Single(a => a.Id == AutoAna));
            new Mantenimiento { Id = 1000, Accion = AccionMantenimiento.Reemplazo }.Cambiar(kit).Cambiar(service);

            baseDatos.Contexto.AddRange(modelo, filtro, correa, tensor, kit);
            baseDatos.Contexto.SaveChanges();
        }

        public void Dispose() => baseDatos.Dispose();

        /// <summary>
        /// Ejecuta la consulta en un scope nuevo que se descarta antes de devolver: si algo no vino cargado,
        /// acceder a esa navegacion despues falla (no hay contexto para el lazy loading).
        /// </summary>
        private IReadOnlyList<Vehiculo> Obtener(long? vehiculoId = null) =>
            baseDatos.EnNuevoScope(sp => sp.GetRequiredService<IConsultaVehiculosParaAvisos>().ObtenerAsync(vehiculoId).GetAwaiter().GetResult());

        [Fact]
        public void SeResuelveDelContenedor()
        {
            Assert.IsType<ConsultaVehiculosParaAvisos>(baseDatos.Get<IConsultaVehiculosParaAvisos>());
        }

        [Fact]
        public void SinRestriccion_TraeTodosLosVehiculosOrdenados()
        {
            Assert.Equal([AutoAna, AutoBeto], Obtener().Select(v => v.Id));
        }

        [Fact]
        public void ComoUsuario_SoloTraeLosPropios()
        {
            baseDatos.Alcance.ComoUsuario(Beto);

            Assert.Equal([AutoBeto], Obtener().Select(v => v.Id));
            Assert.Empty(Obtener(AutoAna));
        }

        [Fact]
        public void TraeCargadoLoQueUsaElCalculo()
        {
            var auto = Assert.Single(Obtener(AutoAna));

            var recomendado = Assert.Single(auto.ModeloVehiculo.RepuestosRecomendados);
            Assert.Equal(Filtro, recomendado.Id);
            Assert.Single(recomendado.PeriodicidadesMantenimiento);

            var mantenimiento = Assert.Single(Assert.Single(auto.ServiciosReparadores).Mantenimientos);
            var kit = Assert.IsAssignableFrom<Kit>(mantenimiento.Recambio);
            Assert.Equal([Correa, Tensor], kit.Repuestos.Select(r => r.Id).OrderBy(i => i));
            Assert.Single(kit.Repuestos.Single(r => r.Id == Correa).PeriodicidadesMantenimiento);
        }
    }
}
