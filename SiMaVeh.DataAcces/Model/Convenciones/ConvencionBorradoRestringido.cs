using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Linq;

namespace SiMaVeh.DataAccess.Model.Convenciones
{
    /// <summary>
    /// Al borrar una entidad, EF no toca las referencias de sus dependientes: las relaciones 1:N opcionales pasan de
    /// ClientSetNull (la regla por defecto) a ClientNoAction.
    /// </summary>
    /// <remarks>
    /// Con ClientSetNull, si los dependientes estaban cargados (lazy loading), EF les ponia la referencia en nulo antes de
    /// borrar y quedaban huerfanos; si no, la base rechazaba el borrado. Ahora el borrado de algo referenciado siempre lo
    /// rechaza la base (en las dos reglas la clave foranea es NO ACTION: el esquema no cambia). La API lo verifica antes
    /// para explicar el motivo (ver SiMaVeh.Api.Model.VerificadorBorrado).
    /// Es una convencion de finalizacion para que alcance tambien a las relaciones que se configuren despues, sin
    /// depender del orden de los configuradores. Las cascadas (tablas N:M y herencia TPT) no se tocan.
    /// </remarks>
    public class ConvencionBorradoRestringido : IModelFinalizingConvention
    {
        public void ProcessModelFinalizing(IConventionModelBuilder modelBuilder, IConventionContext<IConventionModelBuilder> context)
        {
            var claves = modelBuilder.Metadata.GetEntityTypes()
                .SelectMany(e => e.GetDeclaredForeignKeys())
                .Where(fk => fk.DeleteBehavior == DeleteBehavior.ClientSetNull)
                .ToList();

            foreach (var clave in claves)
            {
                clave.Builder.OnDelete(DeleteBehavior.ClientNoAction);
            }
        }
    }
}
