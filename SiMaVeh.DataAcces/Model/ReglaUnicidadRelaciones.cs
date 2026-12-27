using System;
using System.Collections.Generic;

namespace SiMaVeh.DataAccess.Model
{
    /// <summary>
    /// Regla de unicidad entre relaciones: no hay dos entidades del tipo con las mismas entidades relacionadas en todas las
    /// navegaciones indicadas. Con condicion, solo cuentan las entidades que la cumplen (una propiedad booleana en true).
    /// </summary>
    /// <param name="Tipo">Tipo de entidad (las entidades de sus tipos derivados tambien cuentan).</param>
    /// <param name="Navegaciones">Navegaciones simples que, juntas, no se repiten. Si alguna no esta asignada, no se controla.</param>
    /// <param name="Condicion">Propiedad booleana que tiene que estar en true para que la regla aplique, o null si aplica siempre.</param>
    /// <param name="Mensaje">Mensaje del error.</param>
    public sealed record ReglaUnicidadRelaciones(Type Tipo, IReadOnlyList<string> Navegaciones, string Condicion, string Mensaje);
}
