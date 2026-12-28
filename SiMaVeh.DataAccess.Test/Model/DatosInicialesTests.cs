using Microsoft.EntityFrameworkCore;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Validators;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace SiMaVeh.DataAccess.Test.Model
{
    /// <summary>
    /// Los datos iniciales cumplen las reglas que la API aplica a los datos nuevos (decisiones del 2026-12-26): sin
    /// duplicados, con los formatos y sin espacios de mas. Si no, editarlos desde la API fallaria.
    /// </summary>
    public class DatosInicialesTests(ModeloPostgreSql modelo) : IClassFixture<ModeloPostgreSql>
    {
        public static TheoryData<int> Reglas => new(Enumerable.Range(0, VerificadorUnicidad.Reglas.Count));

        [Theory]
        [MemberData(nameof(Reglas))]
        public void NoRepitenDatosUnicos(int indice)
        {
            var regla = VerificadorUnicidad.Reglas[indice];
            var tipos = modelo.Model.GetEntityTypes().Where(e => regla.Tipo.IsAssignableFrom(e.ClrType)).ToList();
            var claveAlcance = regla.Alcance == null
                ? null
                : modelo.Model.FindEntityType(regla.Tipo).FindNavigation(regla.Alcance).ForeignKey.Properties.Single().Name;

            var repetidos = tipos
                .SelectMany(t => t.GetSeedData())
                .Where(s => s.TryGetValue(regla.Propiedad, out var valor) && valor is string { Length: > 0 })
                .GroupBy(s => (((string)s[regla.Propiedad]).ToLowerInvariant(), claveAlcance != null && s.TryGetValue(claveAlcance, out var padre) ? padre : null))
                .Where(g => g.Count() > 1)
                .Select(g => g.Key.Item1)
                .ToList();

            Assert.True(repetidos.Count == 0, $"{regla.Tipo.Name}.{regla.Propiedad} repetido: {string.Join(", ", repetidos)}");
        }

        public static TheoryData<int> ReglasRelaciones => new(Enumerable.Range(0, VerificadorUnicidad.ReglasRelaciones.Count));

        [Theory]
        [MemberData(nameof(ReglasRelaciones))]
        public void NoRepitenRelacionesUnicas(int indice)
        {
            var regla = VerificadorUnicidad.ReglasRelaciones[indice];
            var claves = regla.Navegaciones
                .Select(n => modelo.Model.FindEntityType(regla.Tipo).FindNavigation(n).ForeignKey.Properties.Single().Name)
                .ToList();

            var repetidos = modelo.Model.GetEntityTypes()
                .Where(e => regla.Tipo.IsAssignableFrom(e.ClrType))
                .SelectMany(t => t.GetSeedData())
                .Where(s => regla.Condicion == null || (s.TryGetValue(regla.Condicion, out var condicion) && condicion is true))
                .Where(s => claves.All(k => s.TryGetValue(k, out var valor) && valor != null))
                .GroupBy(s => string.Join("|", claves.Select(k => s[k])))
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            Assert.True(repetidos.Count == 0, $"{regla.Mensaje} ({string.Join(", ", claves)}: {string.Join("; ", repetidos)})");
        }

        [Fact]
        public void PeriodicidadesPorDefectoSinModelo()
        {
            var conModelo = modelo.Model.FindEntityType(typeof(PeriodicidadMantenimiento)).GetSeedData()
                .Where(s => s.TryGetValue(nameof(PeriodicidadMantenimiento.EsDefault), out var esDefault) && esDefault is true)
                .Where(s => s.TryGetValue("ModeloVehiculoId", out var modeloId) && modeloId != null)
                .Select(s => s["Id"])
                .ToList();

            Assert.Empty(conModelo);
        }

        [Theory]
        [InlineData(typeof(Moneda), nameof(Moneda.Id), ValidadorMoneda.PatronCodigo)]
        [InlineData(typeof(Localidad), nameof(Localidad.CPA), ValidadorLocalidad.PatronCPA)]
        [InlineData(typeof(Automovil), nameof(Automovil.Patente), ValidadorAutomovil.PatronPatente)]
        [InlineData(typeof(Telefono), nameof(Telefono.Numero), ValidadorTelefono.PatronNumero)]
        public void CumplenLosFormatos(Type tipo, string propiedad, string patron)
        {
            var invalidos = modelo.Model.FindEntityType(tipo).GetSeedData()
                .Select(s => s.TryGetValue(propiedad, out var valor) ? valor as string : null)
                .Where(v => v != null && !Regex.IsMatch(v, patron))
                .ToList();

            Assert.True(invalidos.Count == 0, $"{tipo.Name}.{propiedad} sin formato: {string.Join(", ", invalidos)}");
        }

        [Fact]
        public void NoTienenEspaciosDeMas()
        {
            //La API recorta los textos que recibe: los iniciales tampoco tienen espacios al principio ni al final.
            var conEspacios = modelo.Model.GetEntityTypes()
                .SelectMany(t => t.GetSeedData().SelectMany(s => s.Select(p => (Tipo: t.ClrType.Name, p.Key, p.Value))))
                .Where(p => p.Value is string texto && texto != texto.Trim())
                .Select(p => $"{p.Tipo}.{p.Key}='{p.Value}'")
                .ToList();

            Assert.True(conEspacios.Count == 0, string.Join(", ", conEspacios.Take(20)));
        }
    }
}
