using Microsoft.EntityFrameworkCore;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Models;
using System.Linq;

namespace SiMaVeh.DataAccess.Test.Model
{
    /// <summary>
    /// Borrar una entidad no toca las referencias de sus dependientes (ConvencionBorradoRestringido).
    /// </summary>
    public class BorradoRestringidoTests(ModeloPostgreSql modelo) : IClassFixture<ModeloPostgreSql>
    {
        [Fact]
        public void NingunaRelacion_PoneLaReferenciaEnNuloAlBorrar()
        {
            var claves = modelo.Model.GetEntityTypes().SelectMany(e => e.GetDeclaredForeignKeys()).ToList();

            Assert.DoesNotContain(claves, fk => fk.DeleteBehavior == DeleteBehavior.ClientSetNull);
            Assert.Contains(claves, fk => fk.DeleteBehavior == DeleteBehavior.ClientNoAction);
            //Las cascadas (tablas N:M y herencia TPT) siguen.
            Assert.Contains(claves, fk => fk.DeleteBehavior == DeleteBehavior.Cascade);
        }

        [Fact]
        public void BorrarConElDependienteCargado_NoLePoneLaReferenciaEnNulo()
        {
            using var db = new BaseDatosEnMemoria();
            var ctx = db.Contexto;
            var marca = new Marca { Nombre = "Marca" };
            var grupo = new GrupoModelo { Nombre = "Grupo" };
            grupo.Cambiar(marca);
            ctx.AddRange(marca, grupo);
            ctx.SaveChanges();

            //El grupo queda cargado en el mismo contexto: con ClientSetNull, EF le ponia MarcaId en nulo.
            ctx.Remove(marca);

            Assert.Equal(marca.Id, ctx.Entry(grupo).Property<long?>("MarcaId").CurrentValue);
            Assert.Equal(EntityState.Unchanged, ctx.Entry(grupo).State);
        }
    }
}
