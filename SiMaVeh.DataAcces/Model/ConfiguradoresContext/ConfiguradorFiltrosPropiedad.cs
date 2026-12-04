using Microsoft.EntityFrameworkCore;
using SiMaVeh.DataAccess.Model.ConfiguradoresContext.Interfaces;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.DataAccess.Model.ConfiguradoresContext
{
    /// <summary>
    /// Filtros globales de propiedad: un Usuario solo ve sus vehiculos, services, mantenimientos y sus telefonos (y los
    /// de los reparadores, que son publicos). El administrador y los procesos internos ven todo.
    /// </summary>
    /// <remarks>
    /// Al aplicarse en el modelo, cubren listas, $expand, navegaciones (lazy loading), busquedas por clave y $ref:
    /// para el Usuario, lo ajeno no existe (404). EF solo admite filtros en la raiz de cada jerarquia (Vehiculo).
    /// Para agregar una entidad con dueno: sumar su filtro aca, siguiendo la cadena hasta el Usuario.
    /// </remarks>
    public class ConfiguradorFiltrosPropiedad : IConfiguradorFiltrosPropiedad
    {
        /// <inheritdoc/>
        public void Configurar(ModelBuilder builder, SiMaVehContext contexto)
        {
            builder.Entity<Vehiculo>().HasQueryFilter(v =>
                contexto.AlcanceSinRestriccion || v.Usuario.Id == contexto.AlcanceUsuarioId);

            builder.Entity<ServicioReparador>().HasQueryFilter(s =>
                contexto.AlcanceSinRestriccion || s.Vehiculo.Usuario.Id == contexto.AlcanceUsuarioId);

            builder.Entity<Mantenimiento>().HasQueryFilter(m =>
                contexto.AlcanceSinRestriccion || m.ServicioReparador.Vehiculo.Usuario.Id == contexto.AlcanceUsuarioId);

            //Persona (Reparador / Usuario) no tiene filtro: "p is Usuario" no se puede traducir cuando EF lo aplica a una
            //consulta sobre Reparador (tipo hermano). Que un Usuario vea solo su propio Usuario lo resuelve la Api
            //(FiltroPropiedadEntidades y UsuariosController). Los datos que cuelgan de un Usuario si estan filtrados.

            //Telefonos de reparadores: publicos (de solo lectura, ver la regla de escritura en la Api). De usuarios: solo los propios.
            builder.Entity<Telefono>().HasQueryFilter(t =>
                contexto.AlcanceSinRestriccion || !(t.Persona is Usuario) || t.Persona.Id == contexto.AlcanceUsuarioId);
        }
    }
}
