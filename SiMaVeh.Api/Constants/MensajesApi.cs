namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Mensajes de error de la API OData y del manejo de errores.
    /// </summary>
    public static class MensajesApi
    {
        public const string RelacionEnCuerpo = "Las relaciones no van en el cuerpo: '{0}' se asigna con $ref.";
        public const string ClaveNoModificable = "El Id no se puede modificar.";
        public const string RegistroEnUso = "El registro está relacionado con otros datos: primero hay que quitar o reasignar esas relaciones.";
        public const string ErrorInesperado = "Se produjo un error inesperado. Consulte el log de SiMaVeh.";
    }
}
