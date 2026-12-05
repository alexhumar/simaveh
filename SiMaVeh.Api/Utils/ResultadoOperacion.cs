using System.Collections.Generic;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Resultado de una operacion sin valor de retorno: estado y mensajes de error.
    /// </summary>
    public class ResultadoOperacion
    {
        /// <summary>
        /// Constructor
        /// </summary>
        protected ResultadoOperacion(EstadoOperacion estado, IReadOnlyList<string> errores)
        {
            Estado = estado;
            Errores = errores;
        }

        /// <summary>
        /// Estado de la operacion.
        /// </summary>
        public EstadoOperacion Estado { get; }

        /// <summary>
        /// Mensajes de error (vacio si se completo).
        /// </summary>
        public IReadOnlyList<string> Errores { get; }

        /// <summary>
        /// Se completo.
        /// </summary>
        public bool EsExitosa => Estado == EstadoOperacion.Ok;

        public static ResultadoOperacion Exitosa() => new(EstadoOperacion.Ok, []);

        public static ResultadoOperacion NoEncontrada() => new(EstadoOperacion.NoEncontrada, []);

        public static ResultadoOperacion Invalida(IReadOnlyList<string> errores) => new(EstadoOperacion.Invalida, errores);

        public static ResultadoOperacion Invalida(string error) => Invalida([error]);
    }
}
