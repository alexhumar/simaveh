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
        /// Agrega los filtros de seguridad de los pedidos OData: la matriz de acceso por operacion
        /// (<see cref="FiltroAccesoEntidades"/>) y las reglas de propiedad que no cubren los filtros de EF
        /// (<see cref="FiltroPropiedadEntidades"/>).
        /// </summary>
        public static void AgregarFiltrosSeguridad(this MvcOptions opciones)
        {
            opciones.Filters.Add<FiltroAccesoEntidades>();
            opciones.Filters.Add<FiltroPropiedadEntidades>();
        }
    }
}
