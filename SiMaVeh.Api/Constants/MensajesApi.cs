namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Mensajes de error de la API OData y del manejo de errores.
    /// </summary>
    public static class MensajesApi
    {
        public const string RelacionEnCuerpo = "Las relaciones no van en el cuerpo: '{0}' se asigna con $ref.";
        public const string ClaveNoModificable = "El Id no se puede modificar.";
        public const string ClaveNoCoincide = "El Id del cuerpo no coincide con el de la URL.";
        public const string EnlaceInvalido = "El enlace de la relación no es válido: tiene que ser la URL de una entidad del tipo de la relación (ej. .../Marcas(5)).";
        public const string PedidoInvalido = "El pedido no es válido.";
        public const string BorradoConRelaciones = "No se puede borrar porque está relacionado con: {0}. Primero hay que quitar o reasignar esas relaciones.";
        public const string RegistroEnUso = "El registro está relacionado con otros datos: primero hay que quitar o reasignar esas relaciones.";
        public const string ErrorInesperado = "Se produjo un error inesperado. Consulte el log de SiMaVeh.";
    }
}
