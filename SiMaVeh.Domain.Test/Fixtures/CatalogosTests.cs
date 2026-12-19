using FluentValidation;
using SiMaVeh.Domain.DataSeed.Fixtures.Aceite.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.FuenteEnergia.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Localidad.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Partido.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Provincia.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.TipoEntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.UbicacionPieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using FluidoNombre = SiMaVeh.Domain.DataSeed.Constants.Fluidos.Fluido;
using PiezaNombre = SiMaVeh.Domain.DataSeed.Constants.Piezas.Pieza;

namespace SiMaVeh.Domain.Test.Fixtures
{
    /// <summary>
    /// Integridad de los catalogos con los que arranca el sistema: modelos, targets de mantenimiento, recambios, neumaticos,
    /// entidades reparadoras y geografia de CABA y Uruguay.
    /// </summary>
    public class CatalogosTests(ContenedorDominio contenedor) : IClassFixture<ContenedorDominio>
    {
        private const string MarcaGenerica = "No especificada";

        private readonly ContenedorDominio contenedor = contenedor;

        private List<DatosGrupoModelo> Grupos => [.. contenedor.Get<IFixtureGrupoModelo>().GetGruposModelo()];

        private List<DatosRepuesto> Repuestos => [.. contenedor.Get<IFixtureRepuesto>().GetRepuestos()];

        private HashSet<long> IdsMarcas => [.. contenedor.Get<IFixtureMarca>().GetMarcas().Select(m => m.Id)];

        private static void AssertSinRepetidos<T>(IEnumerable<T> valores)
        {
            var repetidos = valores.GroupBy(v => v).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

            Assert.True(repetidos.Count == 0, $"Repetidos: {string.Join(", ", repetidos)}");
        }

        private void AssertValidos<T>(IEnumerable<T> entidades)
        {
            var validador = contenedor.Get<IValidator<T>>();

            Assert.NotEmpty(entidades);
            Assert.All(entidades, e => Assert.Empty(validador.Validate(e).Errors));
        }

        private List<string> TargetsRecomendados(Motorizacion motorizacion)
        {
            return [.. contenedor.Get<IRecomendadorMotorizacion>().GetRepuestos(motorizacion).Select(r => r.TargetMantenimiento.Nombre)];
        }

        [Fact]
        public void GruposModelo_TienenIdYNombreUnicosPorMarcaExistente()
        {
            var grupos = Grupos;
            var marcas = IdsMarcas;

            AssertSinRepetidos(grupos.Select(g => g.Id));
            AssertSinRepetidos(grupos.Select(g => (g.Marca.Id, g.Nombre)));
            Assert.All(grupos, g => Assert.Contains(g.Marca.Id, marcas));
            Assert.All(grupos, g => Assert.NotEmpty(g.Modelos));
            AssertValidos(grupos.Select(g => new GrupoModelo { Nombre = g.Nombre }).ToList());
        }

        [Fact]
        public void GruposModelo_SonDeMarcasDeAutomoviles()
        {
            Assert.All(Grupos, g => Assert.Contains(g.Marca.Categorias, c => c.Nombre == "Automóvil"));
        }

        [Fact]
        public void Modelos_TienenIdUnicoYVersionQueSeEntiendeSola()
        {
            var grupos = Grupos;
            var modelos = grupos.SelectMany(g => g.Modelos).ToList();

            AssertSinRepetidos(modelos.Select(m => m.Id));
            AssertSinRepetidos(modelos.Select(m => m.Version));
            Assert.All(grupos, g => Assert.All(g.Modelos, m => Assert.StartsWith($"{g.Nombre} ", m.Version)));
            AssertValidos(modelos.Select(m => new ModeloVehiculo { Version = m.Version }).ToList());
        }

        [Theory]
        [InlineData("Gol Trend 1.6 nafta", Motorizacion.Nafta)]
        [InlineData("Hilux 2.8 diésel", Motorizacion.Diesel)]
        [InlineData("Partner 1.4 GNC", Motorizacion.GNC)]
        [InlineData("Corolla 1.8 híbrido", Motorizacion.Hibrido)]
        [InlineData("RAV4 2.5 híbrido enchufable", Motorizacion.HibridoEnchufable)]
        [InlineData("Dolphin eléctrico", Motorizacion.Electrico)]
        public void Modelos_ArmanLaVersionSegunLaMotorizacion(string version, Motorizacion motorizacion)
        {
            var modelo = Assert.Single(Grupos.SelectMany(g => g.Modelos), m => m.Version == version);

            Assert.Equal(motorizacion, modelo.Motorizacion);
        }

        [Fact]
        public void TargetsMantenimiento_CompartenLaNumeracionSinRepetirIdsNiNombres()
        {
            var piezas = contenedor.Get<IFixturePieza>().GetPiezas().ToList();
            var aceites = contenedor.Get<IFixtureAceite>().GetAceites().ToList();
            var fluidos = contenedor.Get<IFixtureFluido>().GetFluidos().ToList();
            List<DatosEntidadBase<long>> targets = [.. piezas, .. aceites, .. fluidos];

            AssertSinRepetidos(targets.Select(t => t.Id));
            AssertSinRepetidos(targets.Select(t => t.Nombre));
            AssertValidos(piezas.Select(p => new Pieza { Nombre = p.Nombre, Descripcion = p.Descripcion }).ToList());
            AssertValidos(fluidos.Select(f => new Fluido { Nombre = f.Nombre, Descripcion = f.Descripcion }).ToList());
            AssertValidos(aceites.Select(a => new Aceite
            {
                Nombre = a.Nombre,
                Descripcion = a.Descripcion,
                ViscosidadSAEBajaTemperatura = a.ViscosidadSAEBajaTemperatura,
                ViscosidadSAEAltaTemperatura = a.ViscosidadSAEAltaTemperatura
            }).ToList());
            Assert.All(aceites, a => Assert.EndsWith($"{a.ViscosidadSAEBajaTemperatura}W-{a.ViscosidadSAEAltaTemperatura}", a.Nombre));
        }

        [Fact]
        public void Piezas_ConUbicacion_UsanUnaExistenteQueCoincideConElNombre()
        {
            var ubicaciones = contenedor.Get<IFixtureUbicacionPieza>().GetUbicacionesPieza().Select(u => u.Id).ToHashSet();
            var conUbicacion = contenedor.Get<IFixturePieza>().GetPiezas().Where(p => p.UbicacionPieza != null).ToList();

            Assert.Equal(4, conUbicacion.Count);
            AssertSinRepetidos(conUbicacion.Select(p => p.UbicacionPieza.Id));
            Assert.All(conUbicacion, p =>
            {
                Assert.Contains(p.UbicacionPieza.Id, ubicaciones);
                Assert.Equal(p.UbicacionPieza.Izquierda, p.Nombre.Contains("izquierda"));
                Assert.Equal(p.UbicacionPieza.Superior, p.Nombre.Contains("superior"));
            });
        }

        [Fact]
        public void Recambios_CompartenLaNumeracionYSonGenericos()
        {
            var repuestos = Repuestos;
            var kits = contenedor.Get<IFixtureKit>().GetKits().ToList();
            var targets = contenedor.Get<IFixturePieza>().GetPiezas().Select(p => p.Id)
                .Concat(contenedor.Get<IFixtureFluido>().GetFluidos().Select(f => f.Id)).ToHashSet();

            AssertSinRepetidos(repuestos.Select(r => r.Id).Concat(kits.Select(k => k.Id)));
            AssertSinRepetidos(repuestos.Select(r => r.TargetMantenimiento.Id));
            Assert.All(repuestos, r => Assert.Contains(r.TargetMantenimiento.Id, targets));
            Assert.All(repuestos, r => Assert.Equal($"{r.TargetMantenimiento.Nombre} (genérico)", r.CodigoIdentificador));
            Assert.All(repuestos, r => Assert.Equal(MarcaGenerica, r.Marca.Nombre));
            Assert.All(kits, k => Assert.Equal(MarcaGenerica, k.Marca.Nombre));
            AssertValidos(repuestos.Select(r => new Repuesto { CodigoIdentificador = r.CodigoIdentificador }).ToList());
        }

        [Fact]
        public void Kits_TienenNombreYRepuestosExistentesSinRepetir()
        {
            var repuestos = Repuestos.Select(r => r.Id).ToHashSet();
            var kits = contenedor.Get<IFixtureKit>().GetKits().ToList();

            AssertSinRepetidos(kits.Select(k => k.Nombre));
            Assert.All(kits, k =>
            {
                Assert.False(string.IsNullOrWhiteSpace(k.Nombre));
                Assert.True(k.Repuestos.Count > 1, $"El kit {k.Nombre} tiene menos de dos repuestos");
                AssertSinRepetidos(k.Repuestos.Select(r => r.Id));
                Assert.All(k.Repuestos, r => Assert.Contains(r.Id, repuestos));
            });
        }

        [Fact]
        public void Periodicidades_HayUnaSolaPorRepuestoYSonValidas()
        {
            var repuestos = Repuestos.Select(r => r.Id).ToHashSet();
            var periodicidades = contenedor.Get<IFixturePeriodicidadMantenimiento>().GetPeriodicidadesMantenimiento().ToList();

            AssertSinRepetidos(periodicidades.Select(p => p.Id));
            AssertSinRepetidos(periodicidades.Select(p => p.Repuesto.Id));
            Assert.All(periodicidades, p => Assert.Contains(p.Repuesto.Id, repuestos));
            AssertValidos(periodicidades.Select(p => new PeriodicidadMantenimiento { Kilometros = p.Kilometros, Anios = p.Anios }).ToList());
        }

        [Fact]
        public void RepuestosRecomendados_TienenPeriodicidad()
        {
            var conPeriodicidad = contenedor.Get<IFixturePeriodicidadMantenimiento>().GetPeriodicidadesMantenimiento()
                .Select(p => p.Repuesto.TargetMantenimiento.Nombre).ToHashSet();

            //Sin periodicidad, el aviso de un repuesto recomendado no se podria calcular.
            Assert.All(Enum.GetValues<Motorizacion>(), m => Assert.Subset(conPeriodicidad, TargetsRecomendados(m).ToHashSet()));
        }

        [Theory]
        [InlineData(Motorizacion.Nafta, true, true)]
        [InlineData(Motorizacion.Diesel, true, false)]
        [InlineData(Motorizacion.GNC, true, true)]
        [InlineData(Motorizacion.Hibrido, true, true)]
        [InlineData(Motorizacion.HibridoEnchufable, true, true)]
        [InlineData(Motorizacion.Electrico, false, false)]
        public void RepuestosRecomendados_CorrespondenALaMotorizacion(Motorizacion motorizacion, bool combustion, bool bujias)
        {
            var recomendados = TargetsRecomendados(motorizacion);
            string[] deCombustion = [FluidoNombre.AceiteMotor, PiezaNombre.FiltroAceite, PiezaNombre.FiltroAire, PiezaNombre.FiltroCombustible, FluidoNombre.Refrigerante];

            AssertSinRepetidos(recomendados);
            Assert.Subset(recomendados.ToHashSet(),
                new HashSet<string> { PiezaNombre.FiltroHabitaculo, FluidoNombre.LiquidoFrenos, PiezaNombre.PastillasDelanteras, PiezaNombre.Bateria, PiezaNombre.EscobillasDelanteras });
            Assert.All(deCombustion, t => Assert.Equal(combustion, recomendados.Contains(t)));
            Assert.Equal(bujias, recomendados.Contains(PiezaNombre.Bujias));
            Assert.DoesNotContain(PiezaNombre.CorreaDistribucion, recomendados);
        }

        [Theory]
        [InlineData(Motorizacion.Nafta, "Petróleo", "Infinia", "Infinia Diesel")]
        [InlineData(Motorizacion.Diesel, "Petróleo", "Infinia Diesel", "UltraDiesel")]
        [InlineData(Motorizacion.GNC, "Gas natural", "GNC", "Infinia Diesel")]
        [InlineData(Motorizacion.Hibrido, "Petróleo", "Súper 95", "Carga eléctrica rápida")]
        [InlineData(Motorizacion.HibridoEnchufable, "Petróleo", "Carga eléctrica rápida", "Gasoil 10-S")]
        [InlineData(Motorizacion.Electrico, "Electricidad", "Carga eléctrica rápida", "Infinia")]
        public void FuentesEnergiaRecomendadas_CorrespondenALaMotorizacion(Motorizacion motorizacion, string tipo, string recomendada, string noRecomendada)
        {
            var recomendador = contenedor.Get<IRecomendadorMotorizacion>();
            var existentes = contenedor.Get<IFixtureFuenteEnergia>().GetFuentesEnergia().Select(f => f.Id).ToHashSet();

            var fuentes = recomendador.GetFuentesEnergia(motorizacion);

            Assert.Equal(tipo, recomendador.GetTipoFuenteEnergia(motorizacion).Nombre, ignoreCase: true);
            AssertSinRepetidos(fuentes.Select(f => f.Id));
            Assert.All(fuentes, f => Assert.Contains(f.Id, existentes));
            Assert.Contains(fuentes, f => f.Nombre == recomendada);
            Assert.DoesNotContain(fuentes, f => f.Nombre == noRecomendada);
        }

        [Fact]
        public void Neumaticos_TienenIdYModeloUnicosYSonValidos()
        {
            var neumaticos = contenedor.Get<IFixtureNeumatico>().GetNeumaticos().ToList();

            AssertSinRepetidos(neumaticos.Select(n => n.Id));
            AssertSinRepetidos(neumaticos.Select(n => n.Modelo));
            Assert.Contains(neumaticos, n => n.Modelo == "Genérico 185/65 R15 88H");
            Assert.Contains(neumaticos, n => n.Modelo == "Genérico 195/70 R15C 104R");
            Assert.All(neumaticos, n => Assert.Equal(MarcaGenerica, n.Marca.Nombre));
            AssertValidos(neumaticos.Select(n => new Neumatico
            {
                Modelo = n.Modelo,
                Tipo = n.Tipo,
                ConstruccionCarcasa = n.ConstruccionCarcasa,
                AnchuraSeccionalNominal = n.AnchuraSeccionalNominal,
                RelacionAnchoAlto = n.RelacionAnchoAlto,
                DiametroLLanta = n.DiametroLLanta,
                IndiceCarga = n.IndiceCarga,
                IndiceVelocidad = n.IndiceVelocidad
            }).ToList());
        }

        [Fact]
        public void EntidadesReparadoras_HayUnaGenericaPorTipo()
        {
            var tipos = contenedor.Get<IFixtureTipoEntidadReparadora>().GetTiposEntidadReparadora().Select(t => t.Id);
            var entidades = contenedor.Get<IFixtureEntidadReparadora>().GetEntidadesReparadoras().ToList();

            AssertSinRepetidos(entidades.Select(e => e.Id));
            Assert.Equal(tipos.Order(), entidades.Select(e => e.TipoEntidadReparadora.Id).Order());
            AssertValidos(entidades.Select(e => new EntidadReparadora { Nombre = e.Nombre }).ToList());
        }

        [Fact]
        public void CiudadAutonomaDeBuenosAires_Tiene15ComunasY48Barrios()
        {
            var provincia = contenedor.Get<IFixtureProvincia>().GetProvincias().Values.SelectMany(p => p)
                .Single(p => p.Nombre == "Ciudad Autónoma de Buenos Aires");
            var comunas = contenedor.Get<IFixturePartido>().GetPartidos()[provincia.Id];
            var localidades = contenedor.Get<IFixtureLocalidad>().GetLocalidades();
            var barrios = comunas.SelectMany(c => localidades[c.Id]).Select(b => b.Nombre).ToList();

            Assert.Equal(15, comunas.Count);
            Assert.Equal(48, barrios.Count);
            AssertSinRepetidos(barrios);
        }

        [Fact]
        public void Uruguay_TieneUnPartidoPorDepartamentoConSusLocalidades()
        {
            var departamentos = contenedor.Get<IFixtureProvincia>().GetProvincias().Values.Single(p => p.Any(d => d.Nombre == "Montevideo"));
            var partidos = contenedor.Get<IFixturePartido>().GetPartidos();
            var localidades = contenedor.Get<IFixtureLocalidad>().GetLocalidades();

            Assert.Equal(19, departamentos.Count);
            Assert.All(departamentos, d =>
            {
                var partido = Assert.Single(partidos[d.Id]);
                Assert.Equal(d.Nombre, partido.Nombre);
                Assert.NotEmpty(localidades[partido.Id]);
                AssertSinRepetidos(localidades[partido.Id].Select(l => l.Nombre));
            });
        }
    }
}
