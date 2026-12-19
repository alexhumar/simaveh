using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Pieza.FixtureGetters
{
    /// <summary>
    /// Fixture getter de piezas
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class PiezaFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder) : IFixtureGetter<DatosPieza>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosPieza> Get()
        {
            return
            [
                datosEntidadBuilder.BuildPieza(41, Constants.Piezas.Pieza.FiltroAceite, "Filtro del aceite de motor."),
                datosEntidadBuilder.BuildPieza(42, Constants.Piezas.Pieza.FiltroAire, "Filtro del aire de admisión del motor."),
                datosEntidadBuilder.BuildPieza(43, Constants.Piezas.Pieza.FiltroCombustible, "Filtro de combustible."),
                datosEntidadBuilder.BuildPieza(44, Constants.Piezas.Pieza.FiltroHabitaculo, "Filtro de polen del habitáculo."),
                datosEntidadBuilder.BuildPieza(45, Constants.Piezas.Pieza.Bujias, "Juego de bujías de encendido."),
                datosEntidadBuilder.BuildPieza(46, Constants.Piezas.Pieza.BujiasPrecalentamiento, "Juego de bujías de precalentamiento, para motores diésel."),
                datosEntidadBuilder.BuildPieza(47, Constants.Piezas.Pieza.CorreaDistribucion, "Correa de distribución."),
                datosEntidadBuilder.BuildPieza(48, Constants.Piezas.Pieza.TensorDistribucion, "Tensor de la correa de distribución."),
                datosEntidadBuilder.BuildPieza(49, Constants.Piezas.Pieza.CorreaAccesorios, "Correa de accesorios (Poly-V)."),
                datosEntidadBuilder.BuildPieza(50, Constants.Piezas.Pieza.BombaAgua, "Bomba de agua del circuito de refrigeración."),
                datosEntidadBuilder.BuildPieza(51, Constants.Piezas.Pieza.Bateria, "Batería de 12 V."),
                datosEntidadBuilder.BuildPieza(52, Constants.Piezas.Pieza.PastillasDelanteras, "Juego de pastillas de freno delanteras."),
                datosEntidadBuilder.BuildPieza(53, Constants.Piezas.Pieza.PastillasTraseras, "Juego de pastillas de freno traseras."),
                datosEntidadBuilder.BuildPieza(54, Constants.Piezas.Pieza.DiscosDelanteros, "Par de discos de freno delanteros."),
                datosEntidadBuilder.BuildPieza(55, Constants.Piezas.Pieza.DiscosTraseros, "Par de discos de freno traseros."),
                datosEntidadBuilder.BuildPieza(56, Constants.Piezas.Pieza.CintasFreno, "Juego de cintas (zapatas) de freno traseras."),
                datosEntidadBuilder.BuildPieza(57, Constants.Piezas.Pieza.AmortiguadoresDelanteros, "Par de amortiguadores delanteros."),
                datosEntidadBuilder.BuildPieza(58, Constants.Piezas.Pieza.AmortiguadoresTraseros, "Par de amortiguadores traseros."),
                datosEntidadBuilder.BuildPieza(59, Constants.Piezas.Pieza.Embrague, "Conjunto de embrague: placa, disco y crapodina."),
                datosEntidadBuilder.BuildPieza(60, Constants.Piezas.Pieza.EscobillasDelanteras, "Par de escobillas del limpiaparabrisas."),
                datosEntidadBuilder.BuildPieza(61, Constants.Piezas.Pieza.EscobillaTrasera, "Escobilla del limpialuneta."),
                datosEntidadBuilder.BuildPieza(62, Constants.Piezas.Pieza.LamparasFaros, "Lámparas de los faros delanteros."),
                datosEntidadBuilder.BuildPieza(63, "Tensor de correa de accesorios", "Tensor de la correa de accesorios."),
                datosEntidadBuilder.BuildPieza(64, "Termostato", "Termostato del circuito de refrigeración."),
                datosEntidadBuilder.BuildPieza(65, "Radiador", "Radiador del motor."),
                datosEntidadBuilder.BuildPieza(66, "Electroventilador", "Electroventilador del radiador."),
                datosEntidadBuilder.BuildPieza(67, "Alternador", "Alternador."),
                datosEntidadBuilder.BuildPieza(68, "Motor de arranque", "Motor de arranque."),
                datosEntidadBuilder.BuildPieza(69, "Bobina de encendido", "Bobina de encendido."),
                datosEntidadBuilder.BuildPieza(70, "Cables de bujías", "Juego de cables de bujías."),
                datosEntidadBuilder.BuildPieza(71, "Sonda lambda", "Sensor de oxígeno de los gases de escape."),
                datosEntidadBuilder.BuildPieza(72, "Inyectores", "Juego de inyectores."),
                datosEntidadBuilder.BuildPieza(73, "Bomba de combustible", "Bomba de combustible."),
                datosEntidadBuilder.BuildPieza(74, "Junta de tapa de válvulas", "Junta de la tapa de válvulas."),
                datosEntidadBuilder.BuildPieza(75, "Catalizador", "Catalizador del escape."),
                datosEntidadBuilder.BuildPieza(76, "Filtro de partículas", "Filtro de partículas diésel (DPF)."),
                datosEntidadBuilder.BuildPieza(77, "Silenciador", "Silenciador del escape."),
                datosEntidadBuilder.BuildPieza(78, "Tambores de freno", "Par de tambores de freno traseros."),
                datosEntidadBuilder.BuildPieza(79, "Espirales delanteros", "Par de espirales delanteros."),
                datosEntidadBuilder.BuildPieza(80, "Espirales traseros", "Par de espirales traseros."),
                datosEntidadBuilder.BuildPieza(81, "Rótulas", "Juego de rótulas de suspensión."),
                datosEntidadBuilder.BuildPieza(82, "Bieletas", "Juego de bieletas de la barra estabilizadora."),
                datosEntidadBuilder.BuildPieza(83, "Extremos de dirección", "Par de extremos de dirección."),
                datosEntidadBuilder.BuildPieza(84, "Homocinéticas", "Juego de juntas homocinéticas."),
                datosEntidadBuilder.BuildPieza(85, "Rodamientos de rueda delanteros", "Par de rodamientos de las ruedas delanteras."),
                datosEntidadBuilder.BuildPieza(86, "Rodamientos de rueda traseros", "Par de rodamientos de las ruedas traseras."),
                datosEntidadBuilder.BuildPieza(87, "Parrilla de suspensión superior izquierda", "Parrilla de suspensión superior izquierda.", datosEntidadBuilder.Build(izquierda: true, superior: true)),
                datosEntidadBuilder.BuildPieza(88, "Parrilla de suspensión superior derecha", "Parrilla de suspensión superior derecha.", datosEntidadBuilder.Build(izquierda: false, superior: true)),
                datosEntidadBuilder.BuildPieza(89, "Parrilla de suspensión inferior izquierda", "Parrilla de suspensión inferior izquierda.", datosEntidadBuilder.Build(izquierda: true, superior: false)),
                datosEntidadBuilder.BuildPieza(90, "Parrilla de suspensión inferior derecha", "Parrilla de suspensión inferior derecha.", datosEntidadBuilder.Build(izquierda: false, superior: false))
            ];
        }
    }
}
