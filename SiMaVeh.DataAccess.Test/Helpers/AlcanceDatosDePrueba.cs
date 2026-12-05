using SiMaVeh.DataAccess.Model.Interfaces;

namespace SiMaVeh.DataAccess.Test.Helpers
{
    /// <summary>
    /// Alcance de datos configurable para los tests (por defecto, sin restriccion). Se puede cambiar durante el test:
    /// los filtros lo leen en cada consulta.
    /// </summary>
    public class AlcanceDatosDePrueba : IAlcanceDatos
    {
        public bool SinRestriccion { get; set; } = true;

        public long? UsuarioId { get; set; }

        /// <summary>
        /// Pasa a ver solo los datos del Usuario indicado.
        /// </summary>
        public void ComoUsuario(long? usuarioId)
        {
            SinRestriccion = false;
            UsuarioId = usuarioId;
        }
    }
}
