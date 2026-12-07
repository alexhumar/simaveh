using Microsoft.EntityFrameworkCore;
using SiMaVeh.DataAccess.Model.ConfiguradoresContext.Interfaces;
using System;
using System.Linq;

namespace SiMaVeh.DataAccess.Model.ConfiguradoresContext
{
    /// <summary>
    /// Las fechas del dominio (DateTime) se guardan sin zona horaria (timestamp without time zone): se guarda el valor recibido, sin conversion.
    /// </summary>
    /// <remarks>
    /// Por defecto Npgsql mapea DateTime a timestamp with time zone y rechaza los valores cuyo Kind no sea Utc.
    /// Las fechas del dominio (inicio y fin de un servicio, fecha de un tipo de cambio) son fechas de calendario, sin zona.
    /// </remarks>
    public class ConfiguradorFechas : IConfiguradorContext
    {
        public const string TipoColumnaFecha = "timestamp without time zone";

        public void Configurar(ModelBuilder builder)
        {
            //Solo las propiedades declaradas en cada tipo: en las jerarquias, la heredada se configura en la base.
            var fechas = builder.Model.GetEntityTypes()
                .SelectMany(e => e.GetDeclaredProperties())
                .Where(p => Nullable.GetUnderlyingType(p.ClrType) == typeof(DateTime) || p.ClrType == typeof(DateTime));

            foreach (var fecha in fechas)
            {
                fecha.SetColumnType(TipoColumnaFecha);
            }
        }
    }
}
