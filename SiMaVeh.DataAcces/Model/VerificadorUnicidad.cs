using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Model
{
    /// <summary>
    /// Regla de unicidad: el valor de una propiedad de texto no se repite entre las entidades del tipo, sin distinguir
    /// mayusculas. Con alcance, no se repite dentro del mismo padre (la navegacion indicada; sin padre cuenta como uno mas).
    /// </summary>
    /// <param name="Tipo">Tipo de entidad (las entidades de sus tipos derivados tambien cuentan).</param>
    /// <param name="Propiedad">Propiedad de texto que no se repite.</param>
    /// <param name="Alcance">Navegacion al padre dentro del cual no se repite, o null si no se repite en ningun caso.</param>
    /// <param name="Mensaje">Mensaje del error; {0} es el valor repetido.</param>
    public sealed record ReglaUnicidad(Type Tipo, string Propiedad, string Alcance, string Mensaje);

    /// <summary>
    /// Busca, antes de guardar, altas y ediciones que repiten un dato que no se puede repetir (decision del 2026-12-26).
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Lo llama <see cref="SiMaVehContext"/> en cada guardado: cubre altas, ediciones, altas desde el padre y $ref
    /// (cambiar el padre de una provincia puede repetir su nombre en el pais nuevo).</item>
    /// <item>Se ignoran los filtros de propiedad: una patente no se repite aunque el auto sea de otro usuario.</item>
    /// <item>Una edicion solo se controla si cambio la propiedad o el padre: un duplicado que ya estaba en la base no
    /// impide editar otros datos de la entidad.</item>
    /// <item>No hay indices unicos en la base: los datos que ya estaban cargados pueden tener duplicados, y el indice
    /// haria fallar la migracion. Por lo mismo, dos altas del mismo valor en un solo guardado no se detectan.</item>
    /// <item>Las reglas entre relaciones (<see cref="ReglasRelaciones"/>) solo se controlan cuando todas sus relaciones
    /// estan asignadas: como se asignan por $ref, el control llega al asignar la ultima.</item>
    /// </list>
    /// </remarks>
    public class VerificadorUnicidad : IVerificadorUnicidad
    {
        /// <summary>
        /// Datos que no se repiten: nombres de catalogos (algunos dentro de su padre), documento de cada persona (tipo
        /// y numero), patente y numero de chasis.
        /// </summary>
        public static readonly IReadOnlyList<ReglaUnicidad> Reglas =
        [
            new(typeof(Marca), nameof(Marca.Nombre), null, "Ya existe una marca con el nombre '{0}'."),
            new(typeof(Pais), nameof(Pais.Nombre), null, "Ya existe un país con el nombre '{0}'."),
            new(typeof(Moneda), nameof(Moneda.Id), null, "Ya existe una moneda con el código '{0}'."),
            new(typeof(Moneda), nameof(Moneda.Nombre), null, "Ya existe una moneda con el nombre '{0}'."),
            new(typeof(CategoriaMarca), nameof(CategoriaMarca.Nombre), null, "Ya existe una categoría de marca con el nombre '{0}'."),
            new(typeof(TipoDocumento), nameof(TipoDocumento.Nombre), null, "Ya existe un tipo de documento con el nombre '{0}'."),
            new(typeof(TipoTelefono), nameof(TipoTelefono.Nombre), null, "Ya existe un tipo de teléfono con el nombre '{0}'."),
            new(typeof(TipoEntidadReparadora), nameof(TipoEntidadReparadora.Nombre), null, "Ya existe un tipo de entidad reparadora con el nombre '{0}'."),
            new(typeof(TipoFuenteEnergia), nameof(TipoFuenteEnergia.Nombre), null, "Ya existe un tipo de fuente de energía con el nombre '{0}'."),
            new(typeof(Provincia), nameof(Provincia.Nombre), nameof(Provincia.Pais), "Ya existe una provincia con el nombre '{0}' en ese país."),
            new(typeof(Partido), nameof(Partido.Nombre), nameof(Partido.Provincia), "Ya existe un partido con el nombre '{0}' en esa provincia."),
            new(typeof(Localidad), nameof(Localidad.Nombre), nameof(Localidad.Partido), "Ya existe una localidad con el nombre '{0}' en ese partido."),
            new(typeof(GrupoModelo), nameof(GrupoModelo.Nombre), nameof(GrupoModelo.Marca), "Ya existe un grupo de modelo con el nombre '{0}' en esa marca."),
            //Usuarios y reparadores por separado: un reparador tambien puede ser usuario (tener su auto).
            new(typeof(Usuario), nameof(Persona.NumeroDocumento), nameof(Persona.TipoDocumento), "Ya existe un usuario con ese tipo de documento y el número '{0}'."),
            new(typeof(Reparador), nameof(Persona.NumeroDocumento), nameof(Persona.TipoDocumento), "Ya existe un reparador con ese tipo de documento y el número '{0}'."),
            new(typeof(Automovil), nameof(Automovil.Patente), null, "Ya existe un automóvil con la patente '{0}'."),
            new(typeof(Automovil), nameof(Automovil.NumeroChasis), null, "Ya existe un automóvil con el número de chasis '{0}'.")
        ];

        /// <summary>
        /// Combinaciones de relaciones que no se repiten: una periodicidad por repuesto y modelo, y una por defecto por
        /// repuesto (decision del 2026-12-26).
        /// </summary>
        public static readonly IReadOnlyList<ReglaUnicidadRelaciones> ReglasRelaciones =
        [
            new(typeof(PeriodicidadMantenimiento), [nameof(PeriodicidadMantenimiento.Repuesto), nameof(PeriodicidadMantenimiento.ModeloVehiculo)], null,
                "Ya existe una periodicidad de ese repuesto para ese modelo."),
            new(typeof(PeriodicidadMantenimiento), [nameof(PeriodicidadMantenimiento.Repuesto)], nameof(PeriodicidadMantenimiento.EsDefault),
                "Ya existe una periodicidad por defecto de ese repuesto.")
        ];

        private static readonly MethodInfo ExisteGenerico =
            typeof(VerificadorUnicidad).GetMethod(nameof(ExisteAsync), BindingFlags.NonPublic | BindingFlags.Static);

        /// <inheritdoc/>
        public async Task<IReadOnlyList<string>> VerificarAsync(DbContext contexto, CancellationToken cancellationToken = default)
        {
            //Los proxies de lazy loading no notifican cambios: hay que detectarlos para ver las altas, ediciones y $ref.
            contexto.ChangeTracker.DetectChanges();

            var errores = new List<string>();
            var entradas = contexto.ChangeTracker.Entries()
                .Where(e => e.State is EntityState.Added or EntityState.Modified)
                .ToList();

            foreach (var entrada in entradas)
            {
                foreach (var regla in Reglas.Where(r => r.Tipo.IsInstanceOfType(entrada.Entity)))
                {
                    var propiedad = entrada.Property(regla.Propiedad);
                    var alcance = regla.Alcance == null ? null : ClaveForanea(entrada, regla.Alcance);

                    if (propiedad.CurrentValue is not string valor || valor.Length == 0
                        || (entrada.State == EntityState.Modified && !propiedad.IsModified && alcance?.IsModified != true))
                    {
                        continue;
                    }

                    if (await ExisteEnTipoAsync(contexto, regla.Tipo, entrada, regla.Propiedad, valor, alcance == null ? [] : [alcance], cancellationToken))
                    {
                        errores.Add(string.Format(regla.Mensaje, valor));
                    }
                }

                foreach (var regla in ReglasRelaciones.Where(r => r.Tipo.IsInstanceOfType(entrada.Entity)))
                {
                    var claves = regla.Navegaciones.Select(n => ClaveForanea(entrada, n)).ToList();
                    var condicion = regla.Condicion == null ? null : entrada.Property(regla.Condicion);

                    if ((condicion != null && condicion.CurrentValue is not true)
                        || claves.Any(c => c.CurrentValue == null)
                        || (entrada.State == EntityState.Modified && !claves.Any(c => c.IsModified) && condicion?.IsModified != true))
                    {
                        continue;
                    }

                    if (await ExisteEnTipoAsync(contexto, regla.Tipo, entrada, null, null, condicion == null ? claves : [.. claves, condicion], cancellationToken))
                    {
                        errores.Add(regla.Mensaje);
                    }
                }
            }

            return errores;
        }

        private static PropertyEntry ClaveForanea(EntityEntry entrada, string navegacion) =>
            entrada.Property(entrada.Metadata.FindNavigation(navegacion).ForeignKey.Properties.Single().Name);

        private static Task<bool> ExisteEnTipoAsync(DbContext contexto, Type tipo, EntityEntry entrada, string propiedadTexto, string texto,
            IReadOnlyList<PropertyEntry> iguales, CancellationToken cancellationToken) =>
            (Task<bool>)ExisteGenerico.MakeGenericMethod(tipo)
                .Invoke(null, [contexto, entrada, propiedadTexto, texto, iguales, cancellationToken]);

        private static Task<bool> ExisteAsync<TEntidad>(DbContext contexto, EntityEntry entrada, string propiedadTexto, string valorTexto,
            IReadOnlyList<PropertyEntry> iguales, CancellationToken cancellationToken) where TEntidad : class
        {
            //e => [EF.Property<string>(e, texto) != null && EF.Property<string>(e, texto).ToLower() == valor]
            //     [&& EF.Property<T>(e, igual) == valor ...] [&& EF.Property<TId>(e, id) != id (en una edicion)]
            var parametro = Expression.Parameter(typeof(TEntidad), "e");
            Expression condicion = Expression.Constant(true);

            if (propiedadTexto != null)
            {
                var texto = Leer(parametro, propiedadTexto, typeof(string));
                condicion = Expression.AndAlso(
                    Expression.NotEqual(texto, Expression.Constant(null, typeof(string))),
                    Expression.Equal(
                        Expression.Call(texto, nameof(string.ToLower), Type.EmptyTypes),
                        Expression.Constant(valorTexto.ToLowerInvariant())));
            }

            foreach (var igual in iguales)
            {
                var tipo = igual.Metadata.ClrType;
                condicion = Expression.AndAlso(condicion, Expression.Equal(
                    Leer(parametro, igual.Metadata.Name, tipo),
                    Expression.Constant(igual.CurrentValue, tipo)));
            }

            //Un alta todavia no esta en la base; una edicion no se compara consigo misma.
            if (entrada.State == EntityState.Modified)
            {
                var clave = entrada.Metadata.FindPrimaryKey().Properties.Single();
                condicion = Expression.AndAlso(condicion, Expression.NotEqual(
                    Leer(parametro, clave.Name, clave.ClrType),
                    Expression.Constant(entrada.Property(clave.Name).CurrentValue, clave.ClrType)));
            }

            return contexto.Set<TEntidad>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .AnyAsync(Expression.Lambda<Func<TEntidad, bool>>(condicion, parametro), cancellationToken);
        }

        private static MethodCallExpression Leer(ParameterExpression parametro, string propiedad, Type tipo) =>
            Expression.Call(typeof(EF), nameof(EF.Property), [tipo], parametro, Expression.Constant(propiedad));
    }
}