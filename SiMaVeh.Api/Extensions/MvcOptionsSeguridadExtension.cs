using Microsoft.AspNetCore.Mvc;
using SiMaVeh.Api.Seguridad;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Filtros de seguridad de MVC.
    /// </summary>
    public static class MvcOptionsSeguridadExtension
    {
        /// <summary>
        /// Agrega el filtro que aplica la matriz de acceso por entity set a los pedidos OData.
        /// </summary>
        public static void AgregarFiltrosSeguridad(this MvcOptions opciones) => opciones.Filters.Add<FiltroAccesoEntidades>();
    }
}
