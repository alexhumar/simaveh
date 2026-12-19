namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de repuestos
    /// </summary>
    public class DatosRepuesto
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Codigo identificador
        /// </summary>
        public string CodigoIdentificador { get; set; }

        /// <summary>
        /// Marca
        /// </summary>
        public DatosMarca Marca { get; set; }

        /// <summary>
        /// Pieza, aceite o fluido que repone
        /// </summary>
        public DatosEntidadBase<long> TargetMantenimiento { get; set; }
    }
}
