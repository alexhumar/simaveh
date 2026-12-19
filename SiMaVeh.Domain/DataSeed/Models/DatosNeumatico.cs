using SiMaVeh.Domain.Enums;

namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de neumaticos
    /// </summary>
    public class DatosNeumatico
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Marca
        /// </summary>
        public DatosMarca Marca { get; set; }

        /// <summary>
        /// Modelo
        /// </summary>
        public string Modelo { get; set; }

        /// <summary>
        /// Tipo de vehiculo
        /// </summary>
        public TipoVehiculoNeumatico Tipo { get; set; }

        /// <summary>
        /// Construccion de la carcasa
        /// </summary>
        public ConstruccionCarcasaNeumatico ConstruccionCarcasa { get; set; }

        /// <summary>
        /// Anchura seccional nominal, en milimetros
        /// </summary>
        public int AnchuraSeccionalNominal { get; set; }

        /// <summary>
        /// Relacion entre el alto y el ancho, en porcentaje
        /// </summary>
        public int RelacionAnchoAlto { get; set; }

        /// <summary>
        /// Diametro de la llanta, en pulgadas
        /// </summary>
        public int DiametroLLanta { get; set; }

        /// <summary>
        /// Indice de carga
        /// </summary>
        public int IndiceCarga { get; set; }

        /// <summary>
        /// Indice de velocidad
        /// </summary>
        public string IndiceVelocidad { get; set; }
    }
}
