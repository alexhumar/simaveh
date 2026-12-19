namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Motorizacion de un modelo de vehiculo del seed
    /// </summary>
    public enum Motorizacion
    {
        /// <summary>
        /// Nafta
        /// </summary>
        Nafta,

        /// <summary>
        /// Diesel
        /// </summary>
        Diesel,

        /// <summary>
        /// GNC de fabrica
        /// </summary>
        GNC,

        /// <summary>
        /// Hibrido no enchufable, incluidos los leves (MHEV)
        /// </summary>
        Hibrido,

        /// <summary>
        /// Hibrido enchufable o electrico de autonomia extendida
        /// </summary>
        HibridoEnchufable,

        /// <summary>
        /// Electrico
        /// </summary>
        Electrico
    }
}
