using SiMaVeh.Domain.Models.Interfaces;

namespace SiMaVeh.Domain.Models
{
    /// <summary>
    /// Periodicidad Mantenimiento
    /// </summary>
    public class PeriodicidadMantenimiento : DomainMember<long>,
        IEntityChanger<ModeloVehiculo, long, PeriodicidadMantenimiento, long>,
        IEntityChanger<Repuesto, long, PeriodicidadMantenimiento, long>
    {
        /// <summary>
        /// Kilometros entre reemplazos. Opcional: sin valor, el vencimiento es solo por tiempo.
        /// </summary>
        public virtual long? Kilometros { get; set; }

        /// <summary>
        /// Dias del plazo de tiempo (se suman a Meses y Anios). Opcional.
        /// </summary>
        public virtual int? Dias { get; set; }

        /// <summary>
        /// Meses del plazo de tiempo (se suman a Dias y Anios). Opcional.
        /// </summary>
        public virtual int? Meses { get; set; }

        /// <summary>
        /// Anios del plazo de tiempo (se suman a Dias y Meses). Opcional.
        /// </summary>
        public virtual int? Anios { get; set; }

        /// <summary>
        /// Modelo Vehiculo
        /// </summary>
        public virtual ModeloVehiculo ModeloVehiculo { get; set; /*el set no puede ser protected porque rompe OData*/ }

        /// <summary>
        /// Repuesto
        /// </summary>
        public virtual Repuesto Repuesto { get; set; /*el set no puede ser protected porque rompe OData*/ }

        /// <summary>
        /// Es periodicidad default (independiente del modelo vehiculo)
        /// </summary>
        public virtual bool EsDefault { get; set; }

        #region overrides

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat("Periodicidad ", Repuesto?.ToString(), " - ", ModeloVehiculo?.ToString());
        }

        #endregion

        #region IEntityChanger

        /// <summary>
        /// Cambiar modelo vehiculo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public PeriodicidadMantenimiento Cambiar(ModeloVehiculo entity)
        {
            if (entity != null)
            {
                ModeloVehiculo = entity;
            }

            return this;
        }

        /// <summary>
        /// Cambiar repuesto
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public PeriodicidadMantenimiento Cambiar(Repuesto entity)
        {
            if (Repuesto != entity)
            {
                Repuesto?.Quitar(this);
                Repuesto = entity;
                entity?.Agregar(this);
            }

            return this;
        }

        #endregion
    }
}
