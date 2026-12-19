using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Kit.FixtureGetters
{
    /// <summary>
    /// Fixture getter de kits de repuestos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    /// <param name="fixtureRepuesto"></param>
    public class KitFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter,
        IFixtureRepuesto fixtureRepuesto) : IFixtureGetter<DatosKit>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosKit> Get()
        {
            return
            [
                CrearGenerico(31, "Service básico (genérico)", "Aceite de motor y su filtro.",
                [
                    Constants.Fluidos.Fluido.AceiteMotor,
                    Constants.Piezas.Pieza.FiltroAceite
                ]),
                CrearGenerico(32, "Service completo nafta (genérico)", "Aceite de motor, filtros y bujías.",
                [
                    Constants.Fluidos.Fluido.AceiteMotor,
                    Constants.Piezas.Pieza.FiltroAceite,
                    Constants.Piezas.Pieza.FiltroAire,
                    Constants.Piezas.Pieza.FiltroCombustible,
                    Constants.Piezas.Pieza.FiltroHabitaculo,
                    Constants.Piezas.Pieza.Bujias
                ]),
                CrearGenerico(33, "Service completo diésel (genérico)", "Aceite de motor y filtros.",
                [
                    Constants.Fluidos.Fluido.AceiteMotor,
                    Constants.Piezas.Pieza.FiltroAceite,
                    Constants.Piezas.Pieza.FiltroAire,
                    Constants.Piezas.Pieza.FiltroCombustible,
                    Constants.Piezas.Pieza.FiltroHabitaculo
                ]),
                CrearGenerico(34, "Distribución (genérico)", "Correa y tensor de distribución, y bomba de agua.",
                [
                    Constants.Piezas.Pieza.CorreaDistribucion,
                    Constants.Piezas.Pieza.TensorDistribucion,
                    Constants.Piezas.Pieza.BombaAgua
                ]),
                CrearGenerico(35, "Frenos delanteros (genérico)", "Pastillas y discos de freno delanteros.",
                [
                    Constants.Piezas.Pieza.PastillasDelanteras,
                    Constants.Piezas.Pieza.DiscosDelanteros
                ])
            ];
        }

        private DatosKit CrearGenerico(long id, string nombre, string descripcion, IEnumerable<string> nombresTarget)
        {
            var marcaNoEspecificada = marcaFixtureGetter.FindByNombre(Constants.Marcas.Marca.NoEspecificada);

            return datosEntidadBuilder.BuildKit(id, nombre, descripcion, marcaNoEspecificada, [.. nombresTarget.Select(GetRepuesto)]);
        }

        private DatosRepuesto GetRepuesto(string nombreTarget)
        {
            return fixtureRepuesto.GetRepuestos().Single(r => r.TargetMantenimiento.Nombre == nombreTarget);
        }
    }
}
