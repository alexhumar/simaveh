using System;
using System.Collections.Generic;

namespace SiMaVeh.DataAccess.Model
{
    /// <summary>
    /// Se lanza al guardar cuando un alta o una edicion repite un dato que no se puede repetir (ver
    /// <see cref="VerificadorUnicidad"/>). No se guarda nada. La API la responde como 400 con los mensajes.
    /// </summary>
    /// <param name="errores">Un mensaje por cada dato repetido.</param>
    public class ExcepcionDatosDuplicados(IReadOnlyList<string> errores) : Exception(string.Join(" ", errores))
    {
        /// <summary>
        /// Un mensaje por cada dato repetido.
        /// </summary>
        public IReadOnlyList<string> Errores { get; } = errores;
    }
}