using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models.Calculadores.EquipamientoAirbags.Interfaces;
using SiMaVeh.Domain.Models.Calculadores.UbicacionPieza.Interfaces;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Builders
{
    /// <summary>
    /// Builder de Datos Entidad
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="calculadorIdEquipamientoAirbags"></param>
    /// <param name="calculadorIdUbicacionPieza"></param>
    public class DatosEntidadBuilder(ICalculadorIdEquipamientoAirbags calculadorIdEquipamientoAirbags,
        ICalculadorIdUbicacionPieza calculadorIdUbicacionPieza) : IDatosEntidadBuilder
    {
        private readonly ICalculadorIdEquipamientoAirbags calculadorIdEquipamientoAirbags = calculadorIdEquipamientoAirbags;
        private readonly ICalculadorIdUbicacionPieza calculadorIdUbicacionPieza = calculadorIdUbicacionPieza;

        /// <summary>
        /// Build datos entidad general
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        public DatosEntidad Build(long id, string nombre, string descripcion = null)
        {
            return new DatosEntidad
            {
                Descripcion = descripcion,
                Id = id,
                Nombre = nombre
            };
        }

        /// <summary>
        /// Build datos moneda
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <returns></returns>
        public DatosMoneda Build(string id, string nombre)
        {
            return new DatosMoneda
            {
                Id = id,
                Nombre = nombre
            };
        }

        /// <summary>
        /// Build datos marca
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="categorias"></param>
        /// <returns></returns>
        public DatosMarca Build(long id, string nombre, IEnumerable<DatosEntidad> categorias)
        {
            var datosMarca = new DatosMarca
            {
                Id = id,
                Nombre = nombre
            };
            datosMarca.Categorias.AddRange(categorias);

            return datosMarca;
        }

        /// <summary>
        /// Build datos ubicacion pieza
        /// </summary>
        /// <param name="izquierda"></param>
        /// <param name="superior"></param>
        /// <returns></returns>
        public DatosUbicacionPieza Build(bool izquierda, bool superior)
        {
            var result = new DatosUbicacionPieza
            {
                Izquierda = izquierda,
                Superior = superior
            };
            result.Id = calculadorIdUbicacionPieza.Calcular(result);

            return result;
        }

        /// <summary>
        /// Build datos equipamiento airbags
        /// </summary>
        /// <param name="conductor"></param>
        /// <param name="acompanante"></param>
        /// <param name="delanteroIzquierdo"></param>
        /// <param name="delanteroDerecho"></param>
        /// <param name="traseroIzquierdo"></param>
        /// <param name="traseroDerecho"></param>
        /// <returns></returns>
        public DatosEquipamientoAirbags Build(bool conductor, bool acompanante, TipoAirbagLateral delanteroIzquierdo,
            TipoAirbagLateral delanteroDerecho, TipoAirbagLateral traseroIzquierdo, TipoAirbagLateral traseroDerecho)
        {
            var result = new DatosEquipamientoAirbags
            {
                Acompanante = acompanante,
                Conductor = conductor,
                DelanteroDerecho = delanteroDerecho,
                DelanteroIzquierdo = delanteroIzquierdo,
                TraseroDerecho = traseroDerecho,
                TraseroIzquierdo = traseroIzquierdo
            };
            result.Id = calculadorIdEquipamientoAirbags.Calcular(result);

            return result;
        }

        /// <summary>
        /// Build datos fuente energia
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="marca"></param>
        /// <param name="tipoFuenteEnergia"></param>
        /// <returns></returns>
        public DatosFuenteEnergia Build(long id, string nombre, DatosMarca marca, DatosEntidad tipoFuenteEnergia)
        {
            return new DatosFuenteEnergia
            {
                Id = id,
                Marca = marca,
                Nombre = nombre,
                TipoFuenteEnergia = tipoFuenteEnergia
            };
        }

        /// <summary>
        /// Build datos pieza
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="ubicacionPieza"></param>
        /// <returns></returns>
        public DatosPieza BuildPieza(long id, string nombre, string descripcion, DatosUbicacionPieza ubicacionPieza = null)
        {
            return new DatosPieza
            {
                Id = id,
                Nombre = nombre,
                Descripcion = descripcion,
                UbicacionPieza = ubicacionPieza
            };
        }

        /// <summary>
        /// Build datos aceite
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="viscosidadSAEBajaTemperatura"></param>
        /// <param name="viscosidadSAEAltaTemperatura"></param>
        /// <returns></returns>
        public DatosAceite BuildAceite(long id, string nombre, string descripcion, int viscosidadSAEBajaTemperatura, int viscosidadSAEAltaTemperatura)
        {
            return new DatosAceite
            {
                Id = id,
                Nombre = nombre,
                Descripcion = descripcion,
                ViscosidadSAEBajaTemperatura = viscosidadSAEBajaTemperatura,
                ViscosidadSAEAltaTemperatura = viscosidadSAEAltaTemperatura
            };
        }

        /// <summary>
        /// Build datos repuesto
        /// </summary>
        /// <param name="id"></param>
        /// <param name="codigoIdentificador"></param>
        /// <param name="marca"></param>
        /// <param name="targetMantenimiento"></param>
        /// <returns></returns>
        public DatosRepuesto BuildRepuesto(long id, string codigoIdentificador, DatosMarca marca, DatosEntidadBase<long> targetMantenimiento)
        {
            return new DatosRepuesto
            {
                Id = id,
                CodigoIdentificador = codigoIdentificador,
                Marca = marca,
                TargetMantenimiento = targetMantenimiento
            };
        }

        /// <summary>
        /// Build datos kit
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="descripcion"></param>
        /// <param name="marca"></param>
        /// <param name="repuestos"></param>
        /// <returns></returns>
        public DatosKit BuildKit(long id, string nombre, string descripcion, DatosMarca marca, IReadOnlyCollection<DatosRepuesto> repuestos)
        {
            return new DatosKit
            {
                Id = id,
                Nombre = nombre,
                Descripcion = descripcion,
                Marca = marca,
                Repuestos = repuestos
            };
        }

        /// <summary>
        /// Build datos periodicidad mantenimiento
        /// </summary>
        /// <param name="id"></param>
        /// <param name="repuesto"></param>
        /// <param name="kilometros"></param>
        /// <param name="anios"></param>
        /// <returns></returns>
        public DatosPeriodicidadMantenimiento BuildPeriodicidadMantenimiento(long id, DatosRepuesto repuesto, long? kilometros = null, int? anios = null)
        {
            return new DatosPeriodicidadMantenimiento
            {
                Id = id,
                Repuesto = repuesto,
                Kilometros = kilometros,
                Anios = anios
            };
        }

        /// <summary>
        /// Build datos entidad reparadora
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="tipoEntidadReparadora"></param>
        /// <returns></returns>
        public DatosEntidadReparadora BuildEntidadReparadora(long id, string nombre, DatosEntidad tipoEntidadReparadora)
        {
            return new DatosEntidadReparadora
            {
                Id = id,
                Nombre = nombre,
                TipoEntidadReparadora = tipoEntidadReparadora
            };
        }

        /// <summary>
        /// Build datos grupo modelo
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="marca"></param>
        /// <param name="modelos"></param>
        /// <returns></returns>
        public DatosGrupoModelo BuildGrupoModelo(long id, string nombre, DatosMarca marca, IReadOnlyCollection<DatosModeloVehiculo> modelos)
        {
            return new DatosGrupoModelo
            {
                Id = id,
                Nombre = nombre,
                Marca = marca,
                Modelos = modelos
            };
        }
    }
}
