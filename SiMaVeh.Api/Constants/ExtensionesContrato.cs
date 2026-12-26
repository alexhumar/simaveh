namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Extensiones propias (x-*) del contrato OpenAPI.
    /// </summary>
    public static class ExtensionesContrato
    {
        /// <summary>
        /// Roles que pueden ejecutar una operacion de escritura o de administracion.
        /// </summary>
        public const string Roles = "x-simaveh-roles";

        /// <summary>
        /// En una propiedad: reglas que la comparan con otra propiedad de la entidad ({ operador, propiedad }).
        /// </summary>
        public const string Comparaciones = "x-simaveh-comparaciones";

        /// <summary>
        /// En el esquema de una entidad: grupos de propiedades de las que al menos una tiene que tener valor
        /// ({ propiedades, nombre, mensaje }; nombre es el que usa la API en sus errores).
        /// </summary>
        public const string AlMenosUno = "x-simaveh-al-menos-uno";

        /// <summary>
        /// En una operacion de coleccion: maximo de elementos por respuesta (paginacion del servidor). Un $top mayor
        /// devuelve esa cantidad y un @odata.nextLink.
        /// </summary>
        public const string TamanioPagina = "x-simaveh-tamanio-pagina";
    }
}
