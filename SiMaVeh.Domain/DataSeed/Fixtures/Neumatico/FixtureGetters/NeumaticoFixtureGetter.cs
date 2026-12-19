using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using SiMaVeh.Domain.Enums;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.FixtureGetters
{
    /// <summary>
    /// Fixture getter de neumaticos
    /// </summary>
    /// <param name="marcaFixtureGetter"></param>
    public class NeumaticoFixtureGetter(IMarcaFixtureGetter marcaFixtureGetter) : IFixtureGetter<DatosNeumatico>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosNeumatico> Get()
        {
            return
            [
                CrearGenerico(1, TipoVehiculoNeumatico.Pasajero, 145, 70, 13, 71, "T"),
                CrearGenerico(2, TipoVehiculoNeumatico.Pasajero, 145, 80, 13, 75, "T"),
                CrearGenerico(3, TipoVehiculoNeumatico.Pasajero, 155, 70, 13, 75, "T"),
                CrearGenerico(4, TipoVehiculoNeumatico.Pasajero, 155, 80, 13, 79, "T"),
                CrearGenerico(5, TipoVehiculoNeumatico.Pasajero, 165, 70, 13, 79, "T"),
                CrearGenerico(6, TipoVehiculoNeumatico.Pasajero, 175, 70, 13, 82, "T"),
                CrearGenerico(7, TipoVehiculoNeumatico.Pasajero, 165, 65, 14, 79, "T"),
                CrearGenerico(8, TipoVehiculoNeumatico.Pasajero, 165, 70, 14, 81, "T"),
                CrearGenerico(9, TipoVehiculoNeumatico.Pasajero, 175, 65, 14, 82, "T"),
                CrearGenerico(10, TipoVehiculoNeumatico.Pasajero, 175, 70, 14, 84, "T"),
                CrearGenerico(11, TipoVehiculoNeumatico.Pasajero, 175, 80, 14, 88, "T"),
                CrearGenerico(12, TipoVehiculoNeumatico.Pasajero, 185, 60, 14, 82, "H"),
                CrearGenerico(13, TipoVehiculoNeumatico.Pasajero, 185, 65, 14, 86, "T"),
                CrearGenerico(14, TipoVehiculoNeumatico.Pasajero, 185, 70, 14, 88, "T"),
                CrearGenerico(15, TipoVehiculoNeumatico.Pasajero, 195, 60, 14, 86, "H"),
                CrearGenerico(16, TipoVehiculoNeumatico.Pasajero, 195, 70, 14, 91, "T"),
                CrearGenerico(17, TipoVehiculoNeumatico.Pasajero, 175, 65, 15, 84, "T"),
                CrearGenerico(18, TipoVehiculoNeumatico.Pasajero, 185, 60, 15, 84, "H"),
                CrearGenerico(19, TipoVehiculoNeumatico.Pasajero, 185, 65, 15, 88, "H"),
                CrearGenerico(20, TipoVehiculoNeumatico.Pasajero, 195, 50, 15, 82, "V"),
                CrearGenerico(21, TipoVehiculoNeumatico.Pasajero, 195, 55, 15, 85, "V"),
                CrearGenerico(22, TipoVehiculoNeumatico.Pasajero, 195, 60, 15, 88, "H"),
                CrearGenerico(23, TipoVehiculoNeumatico.Pasajero, 195, 65, 15, 91, "H"),
                CrearGenerico(24, TipoVehiculoNeumatico.Pasajero, 205, 60, 15, 91, "H"),
                CrearGenerico(25, TipoVehiculoNeumatico.Pasajero, 205, 65, 15, 94, "H"),
                CrearGenerico(26, TipoVehiculoNeumatico.Pasajero, 205, 70, 15, 96, "T"),
                CrearGenerico(27, TipoVehiculoNeumatico.Pasajero, 185, 55, 16, 83, "V"),
                CrearGenerico(28, TipoVehiculoNeumatico.Pasajero, 195, 55, 16, 87, "V"),
                CrearGenerico(29, TipoVehiculoNeumatico.Pasajero, 195, 60, 16, 89, "H"),
                CrearGenerico(30, TipoVehiculoNeumatico.Pasajero, 205, 55, 16, 91, "V"),
                CrearGenerico(31, TipoVehiculoNeumatico.Pasajero, 205, 60, 16, 92, "H"),
                CrearGenerico(32, TipoVehiculoNeumatico.Pasajero, 215, 55, 16, 93, "V"),
                CrearGenerico(33, TipoVehiculoNeumatico.Pasajero, 215, 60, 16, 95, "H"),
                CrearGenerico(34, TipoVehiculoNeumatico.Pasajero, 215, 65, 16, 98, "H"),
                CrearGenerico(35, TipoVehiculoNeumatico.Pasajero, 225, 55, 16, 95, "V"),
                CrearGenerico(36, TipoVehiculoNeumatico.Pasajero, 245, 70, 16, 107, "T"),
                CrearGenerico(37, TipoVehiculoNeumatico.Pasajero, 255, 70, 16, 111, "T"),
                CrearGenerico(38, TipoVehiculoNeumatico.Pasajero, 265, 70, 16, 112, "T"),
                CrearGenerico(39, TipoVehiculoNeumatico.Pasajero, 205, 50, 17, 89, "V"),
                CrearGenerico(40, TipoVehiculoNeumatico.Pasajero, 205, 55, 17, 91, "V"),
                CrearGenerico(41, TipoVehiculoNeumatico.Pasajero, 215, 45, 17, 87, "V"),
                CrearGenerico(42, TipoVehiculoNeumatico.Pasajero, 215, 50, 17, 91, "V"),
                CrearGenerico(43, TipoVehiculoNeumatico.Pasajero, 215, 55, 17, 94, "V"),
                CrearGenerico(44, TipoVehiculoNeumatico.Pasajero, 215, 60, 17, 96, "H"),
                CrearGenerico(45, TipoVehiculoNeumatico.Pasajero, 225, 45, 17, 91, "W"),
                CrearGenerico(46, TipoVehiculoNeumatico.Pasajero, 225, 50, 17, 94, "V"),
                CrearGenerico(47, TipoVehiculoNeumatico.Pasajero, 225, 60, 17, 99, "H"),
                CrearGenerico(48, TipoVehiculoNeumatico.Pasajero, 225, 65, 17, 102, "H"),
                CrearGenerico(49, TipoVehiculoNeumatico.Pasajero, 235, 65, 17, 104, "H"),
                CrearGenerico(50, TipoVehiculoNeumatico.Pasajero, 265, 65, 17, 112, "H"),
                CrearGenerico(51, TipoVehiculoNeumatico.Pasajero, 225, 40, 18, 88, "W"),
                CrearGenerico(52, TipoVehiculoNeumatico.Pasajero, 225, 45, 18, 91, "W"),
                CrearGenerico(53, TipoVehiculoNeumatico.Pasajero, 225, 55, 18, 98, "V"),
                CrearGenerico(54, TipoVehiculoNeumatico.Pasajero, 235, 45, 18, 94, "W"),
                CrearGenerico(55, TipoVehiculoNeumatico.Pasajero, 235, 50, 18, 97, "V"),
                CrearGenerico(56, TipoVehiculoNeumatico.Pasajero, 235, 60, 18, 103, "H"),
                CrearGenerico(57, TipoVehiculoNeumatico.Pasajero, 265, 60, 18, 110, "H"),
                CrearGenerico(58, TipoVehiculoNeumatico.Pasajero, 235, 55, 19, 101, "V"),
                CrearGenerico(59, TipoVehiculoNeumatico.CamionLigero, 195, 70, 15, 104, "R"),
                CrearGenerico(60, TipoVehiculoNeumatico.CamionLigero, 205, 70, 15, 106, "R"),
                CrearGenerico(61, TipoVehiculoNeumatico.CamionLigero, 205, 75, 16, 110, "R"),
                CrearGenerico(62, TipoVehiculoNeumatico.CamionLigero, 215, 75, 16, 113, "R")
            ];
        }

        private DatosNeumatico CrearGenerico(long id, TipoVehiculoNeumatico tipo, int ancho, int relacionAnchoAlto, int diametroLlanta, int indiceCarga, string indiceVelocidad)
        {
            var sufijoCarga = tipo == TipoVehiculoNeumatico.CamionLigero ? "C" : string.Empty;
            var modelo = $"Genérico {ancho}/{relacionAnchoAlto} R{diametroLlanta}{sufijoCarga} {indiceCarga}{indiceVelocidad}";

            return new DatosNeumatico
            {
                Id = id,
                Marca = marcaFixtureGetter.FindByNombre(Constants.Marcas.Marca.NoEspecificada),
                Modelo = modelo,
                Tipo = tipo,
                ConstruccionCarcasa = ConstruccionCarcasaNeumatico.Radial,
                AnchuraSeccionalNominal = ancho,
                RelacionAnchoAlto = relacionAnchoAlto,
                DiametroLLanta = diametroLlanta,
                IndiceCarga = indiceCarga,
                IndiceVelocidad = indiceVelocidad
            };
        }
    }
}
