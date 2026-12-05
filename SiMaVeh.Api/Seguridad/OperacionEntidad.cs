namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Operacion de escritura sobre un entity set, para la matriz de acceso.
    /// </summary>
    public enum OperacionEntidad
    {
        /// <summary>
        /// POST /Set.
        /// </summary>
        Alta,

        /// <summary>
        /// POST /SetPadre(clave)/Navegacion: alta de un hijo ya vinculado a su padre.
        /// </summary>
        AltaDesdePadre,

        /// <summary>
        /// PUT o PATCH /Set(clave), y altas o bajas de relaciones ($ref).
        /// </summary>
        Modificacion,

        /// <summary>
        /// DELETE /Set(clave).
        /// </summary>
        Baja
    }
}
