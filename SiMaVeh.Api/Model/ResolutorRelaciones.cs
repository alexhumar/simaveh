using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Models.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Resuelve las relaciones simples asignables a partir de los metodos de relacion del dominio (ver
    /// <see cref="IResolutorRelaciones"/>):
    /// <list type="bullet">
    /// <item>Si el tipo tiene un metodo <c>Cambiar{Navegacion}(Relacionado)</c>, se usa ese: es el caso de las entidades con
    /// mas de una navegacion al mismo tipo (TipoCambio y sus monedas).</item>
    /// <item>Si no, el <c>Cambiar</c> de su <see cref="IEntityChanger{TBe, TBeId, TBeReturn, TBeReturnId}"/> para el tipo de la
    /// navegacion, siempre que sea la unica navegacion de ese tipo.</item>
    /// </list>
    /// Nunca se asigna la propiedad de navegacion directamente: el metodo de relacion mantiene los dos lados.
    /// </summary>
    public class ResolutorRelaciones : IResolutorRelaciones
    {
        private readonly ConcurrentDictionary<(Type, string), CambioRelacion> cambios = new();
        private readonly ConcurrentDictionary<Type, IReadOnlyList<string>> asignables = new();

        /// <inheritdoc/>
        public CambioRelacion Resolver(Type tipo, string navegacion)
        {
            ArgumentNullException.ThrowIfNull(tipo);

            return navegacion == null ? null : cambios.GetOrAdd((tipo, navegacion), c => Crear(c.Item1, c.Item2));
        }

        /// <inheritdoc/>
        public IReadOnlyList<string> Asignables(Type tipo)
        {
            ArgumentNullException.ThrowIfNull(tipo);

            return asignables.GetOrAdd(tipo, t => [.. t.GetProperties()
                .Where(p => Resolver(t, p.Name) != null)
                .Select(p => p.Name)
                .OrderBy(n => n, StringComparer.Ordinal)]);
        }

        private static CambioRelacion Crear(Type tipo, string navegacion)
        {
            var propiedad = tipo.GetProperty(navegacion);
            var relacionado = propiedad?.PropertyType;
            var clave = relacionado == null ? null : TipoClave(relacionado);
            if (clave == null)
            {
                return null;
            }

            var metodo = tipo.GetMethod($"Cambiar{navegacion}", [relacionado]);
            if (metodo == null)
            {
                var mismoTipo = tipo.GetProperties().Count(p => p.PropertyType == relacionado);
                var cambiador = tipo.GetInterfaces().FirstOrDefault(i => i.IsGenericType
                    && i.GetGenericTypeDefinition() == typeof(IEntityChanger<,,,>)
                    && i.GetGenericArguments()[0] == relacionado);
                metodo = mismoTipo == 1 ? cambiador?.GetMethod(nameof(IEntityChanger<,,,>.Cambiar)) : null;
            }

            return metodo == null
                ? null
                : new CambioRelacion(navegacion, relacionado, clave, (entidad, relacionada) => Invocar(metodo, entidad, relacionada));
        }

        private static void Invocar(MethodInfo metodo, object entidad, object relacionada)
        {
            try
            {
                metodo.Invoke(entidad, [relacionada]);
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            }
        }

        /// <summary>
        /// Tipo de la clave de una entidad del dominio (el TId de su <see cref="DomainMember{TId}"/>), o null si el tipo no
        /// es una entidad (texto, numero, coleccion).
        /// </summary>
        private static Type TipoClave(Type tipo)
        {
            for (var actual = tipo; actual != null && actual != typeof(object); actual = actual.BaseType)
            {
                if (actual.IsGenericType && actual.GetGenericTypeDefinition() == typeof(DomainMember<>))
                {
                    return actual.GetGenericArguments()[0];
                }
            }

            return null;
        }
    }
}
