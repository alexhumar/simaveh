using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace SiMaVeh.DataAccess.Model.Interfaces
{
    /// <summary>
    /// Antes de guardar, lleva al vehiculo el kilometraje de sus servicios reparadores nuevos o modificados.
    /// </summary>
    public interface ISincronizadorKilometraje
    {
        /// <summary>
        /// Para cada ServicioReparador agregado o modificado con vehiculo, registra su kilometraje en el vehiculo
        /// (<see cref="Domain.Models.Vehiculo.RegistrarKilometraje"/>: solo sube).
        /// </summary>
        /// <param name="changeTracker">ChangeTracker del contexto que se va a guardar.</param>
        void Sincronizar(ChangeTracker changeTracker);
    }
}
