using Microsoft.EntityFrameworkCore;

namespace SiMaVeh.DataAccess.Model.ConfiguradoresContext.Interfaces
{
    /// <summary>
    /// Declara los filtros globales de propiedad (cada Usuario ve solo lo suyo).
    /// </summary>
    /// <remarks>
    /// Recibe el contexto como <see cref="SiMaVehContext"/> (no como interfaz): EF reemplaza las referencias a un
    /// DbContext dentro de un filtro por el contexto de cada consulta. Con otro tipo, el filtro quedaria fijado al
    /// alcance del primer contexto que construyo el modelo.
    /// </remarks>
    public interface IConfiguradorFiltrosPropiedad
    {
        void Configurar(ModelBuilder builder, SiMaVehContext contexto);
    }
}
