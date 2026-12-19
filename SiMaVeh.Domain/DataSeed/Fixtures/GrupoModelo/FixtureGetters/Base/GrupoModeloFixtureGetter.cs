using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base
{
    /// <summary>
    /// Base de los fixture getters de grupos de modelos. Hay uno por marca, con sus grupos y los modelos de cada grupo
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    /// <param name="nombreMarca"></param>
    public abstract class GrupoModeloFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter,
        string nombreMarca) : IFixtureGetter<DatosGrupoModelo>
    {
        /// <summary>
        /// Cilindrada de los modelos electricos
        /// </summary>
        protected const string SinCilindrada = "";

        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public abstract ICollection<DatosGrupoModelo> Get();

        /// <summary>
        /// Construye un grupo con un modelo por motorizacion. Los Ids son fijos: los usan las migraciones
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="modelos"></param>
        /// <returns></returns>
        protected DatosGrupoModelo Grupo(long id, string nombre, params (long Id, string Cilindrada, Motorizacion Motorizacion)[] modelos)
        {
            return datosEntidadBuilder.BuildGrupoModelo(id, nombre, marcaFixtureGetter.FindByNombre(nombreMarca),
                [.. modelos.Select(m => new DatosModeloVehiculo
                {
                    Id = m.Id,
                    Version = CrearVersion(nombre, m.Cilindrada, m.Motorizacion),
                    Motorizacion = m.Motorizacion
                })]);
        }

        /// <summary>
        /// La version incluye el nombre del grupo porque los clientes muestran y buscan los modelos solo por ese campo
        /// </summary>
        private static string CrearVersion(string grupo, string cilindrada, Motorizacion motorizacion)
        {
            var descripcion = motorizacion switch
            {
                Motorizacion.Nafta => "nafta",
                Motorizacion.Diesel => "diésel",
                Motorizacion.GNC => "GNC",
                Motorizacion.Hibrido => "híbrido",
                Motorizacion.HibridoEnchufable => "híbrido enchufable",
                Motorizacion.Electrico => "eléctrico",
                _ => throw new ArgumentOutOfRangeException(nameof(motorizacion), motorizacion, null)
            };

            return cilindrada == SinCilindrada ? $"{grupo} {descripcion}" : $"{grupo} {cilindrada} {descripcion}";
        }
    }
}
