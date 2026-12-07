namespace SiMaVeh.Domain.BusinessLogic.Mantenimientos
{
    /// <summary>
    /// Anticipacion con que un mantenimiento pasa a estar proximo: cuando faltan a lo sumo estos kilometros o estos dias.
    /// </summary>
    /// <param name="Kilometros">Kilometros de anticipacion.</param>
    /// <param name="Dias">Dias de anticipacion.</param>
    public record UmbralesAviso(decimal Kilometros, int Dias);
}
