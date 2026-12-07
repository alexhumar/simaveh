using SiMaVeh.Domain.Test.Helpers;

namespace SiMaVeh.Domain.Test.Models
{
    /// <summary>
    /// Vehiculo.RegistrarKilometraje: el odometro solo sube.
    /// </summary>
    public class VehiculoKilometrajeTests
    {
        [Theory]
        [InlineData(1000, 1500, 1500)] //mayor: sube
        [InlineData(1000, 1000, 1000)] //igual: no cambia
        [InlineData(1000, 400, 1000)] //menor (servicio viejo): no baja
        public void RegistrarKilometraje_SoloSube(decimal actual, decimal registrado, decimal esperado)
        {
            var vehiculo = Crear.Automovil();
            vehiculo.Kilometraje = actual;

            var resultado = vehiculo.RegistrarKilometraje(registrado);

            Assert.Same(vehiculo, resultado);
            Assert.Equal(esperado, vehiculo.Kilometraje);
        }
    }
}
