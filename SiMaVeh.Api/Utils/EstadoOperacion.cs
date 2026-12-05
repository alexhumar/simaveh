namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Resultado de una operacion de un servicio, independiente de HTTP (el controller lo traduce a un status code).
    /// </summary>
    public enum EstadoOperacion
    {
        /// <summary>
        /// Se completo.
        /// </summary>
        Ok,

        /// <summary>
        /// No existe el recurso.
        /// </summary>
        NoEncontrada,

        /// <summary>
        /// Datos invalidos o una regla de negocio lo impide (ver errores).
        /// </summary>
        Invalida,

        /// <summary>
        /// Credenciales invalidas o sesion inexistente.
        /// </summary>
        NoAutenticada
    }
}
