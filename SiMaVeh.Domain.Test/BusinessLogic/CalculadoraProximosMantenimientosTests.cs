using SiMaVeh.Domain.BusinessLogic.Mantenimientos;
using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Test.Helpers;
using System;
using System.Linq;

namespace SiMaVeh.Domain.Test.BusinessLogic
{
    /// <summary>
    /// Reglas del calculo de proximos mantenimientos (specs/02-dominio/mantenimiento.md#proximos-mantenimientos).
    /// </summary>
    public class CalculadoraProximosMantenimientosTests
    {
        private static readonly DateTime hoy = new(2026, 12, 7);
        private static readonly UmbralesAviso umbrales = new(1000, 30);

        private readonly CalculadoraProximosMantenimientos calculadora = new();

        private static Automovil Vehiculo(decimal kilometraje = 1000, int anioFabricacion = 2015)
        {
            var vehiculo = Crear.Automovil();
            vehiculo.Kilometraje = kilometraje;
            vehiculo.AnioFabricacion = anioFabricacion;
            return vehiculo;
        }

        private static PeriodicidadMantenimiento Periodicidad(Repuesto repuesto, long id = 1, long? kilometros = null, int? dias = null,
            int? meses = null, int? anios = null, ModeloVehiculo modelo = null, bool esDefault = false)
        {
            var periodicidad = new PeriodicidadMantenimiento { Id = id, Kilometros = kilometros, Dias = dias, Meses = meses, Anios = anios, EsDefault = esDefault };
            periodicidad.Cambiar(repuesto);
            if (modelo != null)
            {
                periodicidad.Cambiar(modelo);
            }

            return periodicidad;
        }

        /// <summary>
        /// Agrega al vehiculo un servicio terminado en <paramref name="fechaFin"/> con un mantenimiento sobre el recambio.
        /// </summary>
        private static ServicioReparador Servicio(Vehiculo vehiculo, long id, DateTime fechaFin, decimal kilometraje, Recambio recambio,
            AccionMantenimiento accion = AccionMantenimiento.Reemplazo)
        {
            var servicio = new ServicioReparador { Id = id, FechaInicio = fechaFin, FechaFin = fechaFin, KilometrajeVehiculo = kilometraje };
            vehiculo.Agregar(servicio);
            var mantenimiento = new Mantenimiento { Id = id, Accion = accion };
            mantenimiento.Cambiar(recambio);
            servicio.Agregar(mantenimiento);
            return servicio;
        }

        private ProximoMantenimiento Unico(Vehiculo vehiculo) => Assert.Single(calculadora.Calcular(vehiculo, hoy, umbrales));

        [Fact]
        public void SinRepuestosControlados_NoDevuelveNada()
        {
            Assert.Empty(calculadora.Calcular(Vehiculo(), hoy, umbrales));
        }

        [Fact]
        public void RepuestoRecomendado_SinPeriodicidad_NoSeInforma()
        {
            var vehiculo = Vehiculo();
            vehiculo.ModeloVehiculo.Agregar(Crear.Repuesto());

            Assert.Empty(calculadora.Calcular(vehiculo, hoy, umbrales));
        }

        [Fact]
        public void RepuestoRecomendado_SinHistorial_SeCuentaDesdeCeroKmYFabricacion()
        {
            var vehiculo = Vehiculo(kilometraje: 8500, anioFabricacion: 2026);
            var repuesto = Crear.Repuesto();
            vehiculo.ModeloVehiculo.Agregar(repuesto);
            Periodicidad(repuesto, kilometros: 10000, anios: 1, esDefault: true);

            var proximo = Unico(vehiculo);

            Assert.True(proximo.SinHistorial);
            Assert.Equal(0, proximo.KilometrajeBase);
            Assert.Equal(new DateTime(2026, 1, 1), proximo.FechaBase);
            Assert.Equal(10000, proximo.KilometrajeVencimiento);
            Assert.Equal(new DateTime(2027, 1, 1), proximo.FechaVencimiento);
            Assert.Equal(1500, proximo.KilometrosRestantes);
            Assert.Equal(25, proximo.DiasRestantes);
            Assert.Equal(EstadoProximoMantenimiento.Proximo, proximo.Estado);
        }

        [Fact]
        public void VencidoPorKilometros_AunqueFalteTiempo()
        {
            var vehiculo = Vehiculo(kilometraje: 61000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, anios: 1, esDefault: true);
            Servicio(vehiculo, 1, hoy.AddMonths(-2), 50000, repuesto);

            var proximo = Unico(vehiculo);

            Assert.False(proximo.SinHistorial);
            Assert.Equal(60000, proximo.KilometrajeVencimiento);
            Assert.Equal(-1000, proximo.KilometrosRestantes);
            Assert.Equal(EstadoProximoMantenimiento.Vencido, proximo.Estado);
        }

        [Fact]
        public void VencidoPorTiempo_AunqueFaltenKilometros()
        {
            var vehiculo = Vehiculo(kilometraje: 51000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, meses: 6, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2026, 5, 25), 50000, repuesto); //vencio el 25/11

            var proximo = Unico(vehiculo);

            Assert.Equal(-12, proximo.DiasRestantes);
            Assert.Equal(EstadoProximoMantenimiento.Vencido, proximo.Estado);
        }

        [Fact]
        public void ElDiaDelVencimiento_EstaVencido()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, dias: 30, esDefault: true);
            Servicio(vehiculo, 1, hoy.AddDays(-30), 50000, repuesto);

            Assert.Equal(EstadoProximoMantenimiento.Vencido, Unico(vehiculo).Estado);
        }

        [Theory]
        [InlineData(59000, "2026-11-07", EstadoProximoMantenimiento.Proximo)] //faltan exactamente 1000 km
        [InlineData(58999, "2026-11-07", EstadoProximoMantenimiento.AlDia)] //faltan 1001 km
        [InlineData(50000, "2025-01-06", EstadoProximoMantenimiento.Proximo)] //vence el 6/1: faltan 30 dias
        [InlineData(50000, "2025-01-07", EstadoProximoMantenimiento.AlDia)] //vence el 7/1: faltan 31 dias
        public void Umbrales_DefinenSiEstaProximo(decimal kilometraje, string fechaReemplazo, EstadoProximoMantenimiento esperado)
        {
            var vehiculo = Vehiculo(kilometraje: kilometraje);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, anios: 2, esDefault: true);
            Servicio(vehiculo, 1, DateTime.Parse(fechaReemplazo, System.Globalization.CultureInfo.InvariantCulture), 50000, repuesto);

            Assert.Equal(esperado, Unico(vehiculo).Estado);
        }

        [Fact]
        public void SoloKilometros_NoTieneFechaDeVencimiento()
        {
            var vehiculo = Vehiculo(kilometraje: 52000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2010, 1, 1), 50000, repuesto);

            var proximo = Unico(vehiculo);

            Assert.Null(proximo.FechaVencimiento);
            Assert.Null(proximo.DiasRestantes);
            Assert.Equal(EstadoProximoMantenimiento.AlDia, proximo.Estado);
        }

        [Fact]
        public void PlazoDeTiempo_SumaAniosMesesYDias()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, anios: 1, meses: 6, dias: 10, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2026, 1, 15), 50000, repuesto);

            var proximo = Unico(vehiculo);

            Assert.Null(proximo.KilometrajeVencimiento);
            Assert.Equal(new DateTime(2027, 7, 25), proximo.FechaVencimiento);
        }

        [Fact]
        public void SeCuentaDesdeElUltimoReemplazo()
        {
            var vehiculo = Vehiculo(kilometraje: 70000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2025, 1, 1), 50000, repuesto);
            var ultimo = Servicio(vehiculo, 2, new DateTime(2026, 1, 1), 65000, repuesto);
            Servicio(vehiculo, 3, new DateTime(2026, 6, 1), 68000, repuesto, AccionMantenimiento.Reparacion);

            var proximo = Unico(vehiculo);

            Assert.Same(ultimo, proximo.UltimoReemplazo);
            Assert.Equal(65000, proximo.KilometrajeBase);
            Assert.Equal(75000, proximo.KilometrajeVencimiento);
        }

        [Fact]
        public void KitReemplazado_CuentaComoReemplazoDeSusRepuestos()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var correa = Crear.Repuesto(1);
            var tensor = Crear.Repuesto(2);
            Periodicidad(correa, id: 1, kilometros: 60000, esDefault: true);
            Periodicidad(tensor, id: 2, kilometros: 60000, esDefault: true);
            var kit = Crear.Kit();
            kit.Agregar(correa);
            kit.Agregar(tensor);
            Servicio(vehiculo, 1, new DateTime(2026, 1, 1), 40000, kit);

            var proximos = calculadora.Calcular(vehiculo, hoy, umbrales);

            Assert.Equal(new[] { correa, tensor }, proximos.Select(p => p.Repuesto));
            Assert.All(proximos, p => Assert.Equal(100000, p.KilometrajeVencimiento));
        }

        [Fact]
        public void RepuestoRecomendadoYReemplazado_SeInformaUnaSolaVez()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var repuesto = Crear.Repuesto();
            vehiculo.ModeloVehiculo.Agregar(repuesto);
            Periodicidad(repuesto, kilometros: 10000, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2026, 1, 1), 45000, repuesto);

            Assert.False(Unico(vehiculo).SinHistorial);
        }

        [Fact]
        public void PeriodicidadDelModelo_TienePrioridadSobreLaDefault()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var repuesto = Crear.Repuesto();
            vehiculo.ModeloVehiculo.Agregar(repuesto);
            Periodicidad(repuesto, id: 1, kilometros: 10000, esDefault: true);
            var delModelo = Periodicidad(repuesto, id: 2, kilometros: 15000, modelo: vehiculo.ModeloVehiculo);
            Periodicidad(repuesto, id: 3, kilometros: 5000, modelo: Crear.ModeloVehiculo(99));

            Assert.Same(delModelo, Unico(vehiculo).Periodicidad);
        }

        [Fact]
        public void PeriodicidadDeOtroModelo_NoSeAplica()
        {
            var vehiculo = Vehiculo(kilometraje: 50000);
            var repuesto = Crear.Repuesto();
            vehiculo.ModeloVehiculo.Agregar(repuesto);
            Periodicidad(repuesto, kilometros: 5000, modelo: Crear.ModeloVehiculo(99));

            Assert.Empty(calculadora.Calcular(vehiculo, hoy, umbrales));
        }

        [Fact]
        public void KilometrajeActual_EsElMayorEntreElVehiculoYSusServicios()
        {
            var vehiculo = Vehiculo(kilometraje: 1000);
            var repuesto = Crear.Repuesto();
            Periodicidad(repuesto, kilometros: 10000, esDefault: true);
            Servicio(vehiculo, 1, new DateTime(2026, 1, 1), 55000, repuesto);

            var proximo = Unico(vehiculo);

            Assert.Equal(55000, proximo.KilometrajeActual);
            Assert.Equal(10000, proximo.KilometrosRestantes);
        }
    }
}
