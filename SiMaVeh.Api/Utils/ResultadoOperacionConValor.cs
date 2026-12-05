using System.Collections.Generic;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Resultado de una operacion que devuelve un valor cuando se completa.
    /// </summary>
    /// <typeparam name="T">Tipo del valor.</typeparam>
    public class ResultadoOperacion<T> : ResultadoOperacion
    {
        private ResultadoOperacion(EstadoOperacion estado, T valor, IReadOnlyList<string> errores) : base(estado, errores)
        {
            Valor = valor;
        }

        /// <summary>
        /// Valor (solo si se completo).
        /// </summary>
        public T Valor { get; }

        public static ResultadoOperacion<T> Exitosa(T valor) => new(EstadoOperacion.Ok, valor, []);

        public static new ResultadoOperacion<T> NoEncontrada() => new(EstadoOperacion.NoEncontrada, default, []);

        public static new ResultadoOperacion<T> Invalida(IReadOnlyList<string> errores) => new(EstadoOperacion.Invalida, default, errores);

        public static new ResultadoOperacion<T> Invalida(string error) => Invalida([error]);

        public static ResultadoOperacion<T> NoAutenticada(string error = null) =>
            new(EstadoOperacion.NoAutenticada, default, error == null ? [] : [error]);
    }
}
