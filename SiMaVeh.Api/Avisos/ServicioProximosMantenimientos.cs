using Microsoft.Extensions.Options;
using SiMaVeh.Api.Avisos.Dtos;
using SiMaVeh.Api.Avisos.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Consultas.Interfaces;
using SiMaVeh.Domain.BusinessLogic.Mantenimientos;
using SiMaVeh.Domain.BusinessLogic.Mantenimientos.Interfaces;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Avisos
{
    /// <summary>
    /// Calcula en el momento los proximos mantenimientos: no se guardan ni hay procesos en segundo plano.
    /// La propiedad la resuelven los filtros globales del contexto (un Usuario solo ve sus vehiculos; el Administrador, todos).
    /// </summary>
    public class ServicioProximosMantenimientos(IConsultaVehiculosParaAvisos consulta, ICalculadoraProximosMantenimientos calculadora,
        IOptions<OpcionesAvisosMantenimiento> opciones, TimeProvider reloj) : IServicioProximosMantenimientos
    {
        private readonly IConsultaVehiculosParaAvisos consulta = consulta;
        private readonly ICalculadoraProximosMantenimientos calculadora = calculadora;
        private readonly OpcionesAvisosMantenimiento opciones = opciones.Value;
        private readonly TimeProvider reloj = reloj;

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<IReadOnlyList<ProximoMantenimientoDto>>> ListarAsync(long? vehiculoId)
        {
            var vehiculos = await consulta.ObtenerAsync(vehiculoId);
            if (vehiculoId.HasValue && vehiculos.Count == 0)
            {
                return ResultadoOperacion<IReadOnlyList<ProximoMantenimientoDto>>.NoEncontrada();
            }

            //Las fechas de los servicios se guardan sin zona horaria (hora local): "hoy" tambien es local.
            var hoy = reloj.GetLocalNow().DateTime.Date;
            var umbrales = new UmbralesAviso(opciones.KilometrosAnticipacion, opciones.DiasAnticipacion);

            IReadOnlyList<ProximoMantenimientoDto> proximos = vehiculos
                .SelectMany(v => calculadora.Calcular(v, hoy, umbrales))
                .OrderBy(p => p.Estado)
                .ThenBy(p => p.DiasRestantes ?? int.MaxValue)
                .ThenBy(p => p.KilometrosRestantes ?? decimal.MaxValue)
                .ThenBy(p => p.Vehiculo.Id)
                .ThenBy(p => p.Repuesto.Id)
                .Select(ADto)
                .ToList();

            return ResultadoOperacion<IReadOnlyList<ProximoMantenimientoDto>>.Exitosa(proximos);
        }

        private static ProximoMantenimientoDto ADto(ProximoMantenimiento proximo) => new(
            proximo.Vehiculo.Id,
            proximo.Vehiculo is Automovil automovil ? automovil.Patente : proximo.Vehiculo.ToString(),
            proximo.Repuesto.Id,
            proximo.Repuesto.CodigoIdentificador,
            proximo.Repuesto.TargetMantenimiento?.Nombre,
            proximo.Estado,
            proximo.KilometrajeActual,
            proximo.SinHistorial,
            proximo.UltimoReemplazo?.KilometrajeVehiculo,
            Fecha(proximo.UltimoReemplazo?.FechaFin),
            proximo.KilometrajeVencimiento,
            Fecha(proximo.FechaVencimiento),
            proximo.KilometrosRestantes,
            proximo.DiasRestantes);

        private static DateOnly? Fecha(DateTime? fecha) => fecha.HasValue ? DateOnly.FromDateTime(fecha.Value) : null;
    }
}
