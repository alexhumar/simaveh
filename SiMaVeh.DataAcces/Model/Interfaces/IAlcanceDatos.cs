namespace SiMaVeh.DataAccess.Model.Interfaces
{
    /// <summary>
    /// Que datos propios puede ver quien hace el pedido. Lo usan los filtros globales de <see cref="SiMaVehContext"/>.
    /// </summary>
    /// <remarks>
    /// Se implementa en la capa Api, a partir de la cuenta autenticada. No hay implementacion por defecto en DataAccess:
    /// si faltara el registro, el contenedor falla en lugar de mostrar todo.
    /// </remarks>
    public interface IAlcanceDatos
    {
        /// <summary>
        /// Ve todo (administrador, o procesos sin usuario como la inicializacion).
        /// </summary>
        bool SinRestriccion { get; }

        /// <summary>
        /// Usuario del dominio cuyos datos puede ver, o null si no tiene (entonces no ve datos propios).
        /// </summary>
        long? UsuarioId { get; }
    }
}
