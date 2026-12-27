using System;
using System.Collections.Generic;

namespace SiMaVeh.DataAccess.Model
{
    /// <summary>
    /// Se lanza cuando un cambio no cumple las reglas del dominio y no se guarda nada (por ejemplo, la entidad que resulta de
    /// un $ref no pasa su validador). La API la responde como 400 con los mensajes.
    /// </summary>
    /// <param name="errores">Un mensaje por cada regla que no se cumple.</param>
    public class ExcepcionCambioRechazado(IReadOnlyList<string> errores) : Exception(string.Join(" ", errores))
    {
        /// <summary>
        /// Un mensaje por cada regla que no se cumple.
        /// </summary>
        public IReadOnlyList<string> Errores { get; } = errores;
    }
}
