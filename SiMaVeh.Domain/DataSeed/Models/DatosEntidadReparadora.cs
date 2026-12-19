namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de entidades reparadoras
    /// </summary>
    public class DatosEntidadReparadora : DatosEntidadBase<long>
    {
        /// <summary>
        /// Tipo de entidad reparadora
        /// </summary>
        public DatosEntidad TipoEntidadReparadora { get; set; }
    }
}
