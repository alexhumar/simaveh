using FluentValidation;
using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Test.Helpers;
using SiMaVeh.Domain.Validators;
using SiMaVeh.Domain.Validators.Reglas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.Test.Validators
{
    /// <summary>
    /// Para cada validador: una entidad valida no tiene errores, y cada regla violada por separado
    /// produce un error sobre la propiedad correspondiente.
    /// </summary>
    public class ValidadoresTests
    {
        public record Invalidacion(string Descripcion, string Propiedad, Action<object> Aplicar);

        public record Caso(IValidator Validador, Func<object> CrearValido, Invalidacion[] Invalidaciones);

        private static Invalidacion I<T>(string descripcion, string propiedad, Action<T> aplicar) => new(descripcion, propiedad, o => aplicar((T)o));

        private static Caso C<T>(AbstractValidator<T> validador, Func<T> crearValido, params Invalidacion[] invalidaciones) => new(validador, () => crearValido(), invalidaciones);

        private static readonly string textoLargo = new('x', 101);

        private static Invalidacion[] NombreObligatorio<T>(Action<T, string> setNombre) =>
        [
            I<T>("Nombre null", "Nombre", e => setNombre(e, null)),
            I<T>("Nombre vacio", "Nombre", e => setNombre(e, string.Empty)),
        ];

        private static Invalidacion[] TargetMantenimiento<T>() where T : TargetMantenimiento =>
        [
            .. NombreObligatorio<T>((e, v) => e.Nombre = v),
            I<T>("Descripcion null", "Descripcion", e => e.Descripcion = null),
            I<T>("Descripcion vacia", "Descripcion", e => e.Descripcion = string.Empty),
        ];

        private static Invalidacion[] Persona<T>() where T : Persona =>
        [
            .. NombreObligatorio<T>((e, v) => e.Nombre = v),
            I<T>("Apellido null", "Apellido", e => e.Apellido = null),
            I<T>("Apellido vacio", "Apellido", e => e.Apellido = string.Empty),
            I<T>("NumeroDocumento null", "NumeroDocumento", e => e.NumeroDocumento = null),
            I<T>("NumeroDocumento vacio", "NumeroDocumento", e => e.NumeroDocumento = string.Empty),
        ];

        private static Invalidacion[] TipoConDescripcion<T>(Action<T, string> setNombre, Action<T, string> setDescripcion) =>
        [
            .. NombreObligatorio(setNombre),
            I<T>("Descripcion de mas de 100 caracteres", "Descripcion", e => setDescripcion(e, textoLargo)),
        ];

        private static readonly Dictionary<string, Caso> casos = new()
        {
            ["Aceite"] = C(new ValidadorAceite(), () => Crear.Aceite(),
            [
                .. TargetMantenimiento<Aceite>(),
                I<Aceite>("Viscosidad alta negativa", "ViscosidadSAEAltaTemperatura", e => e.ViscosidadSAEAltaTemperatura = -1),
                I<Aceite>("Viscosidad baja negativa", "ViscosidadSAEBajaTemperatura", e => e.ViscosidadSAEBajaTemperatura = -1),
            ]),
            ["Automovil"] = C(new ValidadorAutomovil(), () => Crear.Automovil(),
                I<Automovil>("NumeroChasis null", "NumeroChasis", e => e.NumeroChasis = null),
                I<Automovil>("NumeroChasis vacio", "NumeroChasis", e => e.NumeroChasis = string.Empty),
                I<Automovil>("Patente null", "Patente", e => e.Patente = null),
                I<Automovil>("Patente vacia", "Patente", e => e.Patente = string.Empty),
                I<Automovil>("Patente corta", "Patente", e => e.Patente = "AB12"),
                I<Automovil>("Patente en minusculas", "Patente", e => e.Patente = "aa123bb"),
                I<Automovil>("Patente con espacios", "Patente", e => e.Patente = "AA 123 BB"),
                I<Automovil>("AnioFabricacion 1890", "AnioFabricacion", e => e.AnioFabricacion = 1890),
                I<Automovil>("Kilometraje negativo", "Kilometraje", e => e.Kilometraje = -1)),
            ["CategoriaMarca"] = C(new ValidadorCategoriaMarca(), () => Crear.CategoriaMarca(), NombreObligatorio<CategoriaMarca>((e, v) => e.Nombre = v)),
            ["Direccion"] = C(new ValidadorDireccion(), () => Crear.Direccion(),
                I<Direccion>("Calle null", "Calle", e => e.Calle = null),
                I<Direccion>("Calle vacia", "Calle", e => e.Calle = string.Empty),
                I<Direccion>("NumeroCalle 0", "NumeroCalle", e => e.NumeroCalle = 0)),
            ["EntidadReparadora"] = C(new ValidadorEntidadReparadora(), () => Crear.EntidadReparadora(), NombreObligatorio<EntidadReparadora>((e, v) => e.Nombre = v)),
            ["EquipamientoAirbags"] = C(new ValidadorEquipamientoAirbags(), Crear.EquipamientoAirbags,
                I<EquipamientoAirbags>("DelanteroDerecho fuera del enum", "DelanteroDerecho", e => e.DelanteroDerecho = (TipoAirbagLateral)99),
                I<EquipamientoAirbags>("DelanteroIzquierdo fuera del enum", "DelanteroIzquierdo", e => e.DelanteroIzquierdo = (TipoAirbagLateral)99),
                I<EquipamientoAirbags>("TraseroDerecho fuera del enum", "TraseroDerecho", e => e.TraseroDerecho = (TipoAirbagLateral)99),
                I<EquipamientoAirbags>("TraseroIzquierdo fuera del enum", "TraseroIzquierdo", e => e.TraseroIzquierdo = (TipoAirbagLateral)99)),
            ["Fluido"] = C(new ValidadorFluido(), () => Crear.Fluido(), TargetMantenimiento<Fluido>()),
            ["FuenteEnergia"] = C(new ValidadorFuenteEnergia(), () => Crear.FuenteEnergia(), NombreObligatorio<FuenteEnergia>((e, v) => e.Nombre = v)),
            ["GrupoModelo"] = C(new ValidadorGrupoModelo(), () => Crear.GrupoModelo(), NombreObligatorio<GrupoModelo>((e, v) => e.Nombre = v)),
            ["Kit"] = C(new ValidadorKit(), () => Crear.Kit()),
            ["Localidad"] = C(new ValidadorLocalidad(), () => Crear.Localidad(),
            [
                .. NombreObligatorio<Localidad>((e, v) => e.Nombre = v),
                I<Localidad>("CPA de tres digitos", "CPA", e => e.CPA = "187"),
                I<Localidad>("CPA incompleto", "CPA", e => e.CPA = "B1876AB"),
            ]),
            ["Mantenimiento"] = C(new ValidadorMantenimiento(), () => Crear.Mantenimiento(),
                I<Mantenimiento>("Accion fuera del enum", "Accion", e => e.Accion = (AccionMantenimiento)99),
                I<Mantenimiento>("MontoRecambio negativo", "MontoRecambio", e => e.MontoRecambio = -1)),
            ["Marca"] = C(new ValidadorMarca(), () => Crear.Marca(), NombreObligatorio<Marca>((e, v) => e.Nombre = v)),
            ["ModeloVehiculo"] = C(new ValidadorModeloVehiculo(), () => Crear.ModeloVehiculo(),
                I<ModeloVehiculo>("Version null", "Version", e => e.Version = null),
                I<ModeloVehiculo>("Version vacia", "Version", e => e.Version = string.Empty)),
            ["Moneda"] = C(new ValidadorMoneda(), () => Crear.Moneda(),
            [
                .. NombreObligatorio<Moneda>((e, v) => e.Nombre = v),
                I<Moneda>("Id null", "Id", e => e.Id = null),
                I<Moneda>("Id vacio", "Id", e => e.Id = string.Empty),
                I<Moneda>("Id de dos letras", "Id", e => e.Id = "AR"),
                I<Moneda>("Id con digitos", "Id", e => e.Id = "AR1"),
                I<Moneda>("Id en minusculas", "Id", e => e.Id = "ars"),
            ]),
            ["Neumatico"] = C(new ValidadorNeumatico(), () => Crear.Neumatico(),
                I<Neumatico>("AnchuraSeccionalNominal 0", "AnchuraSeccionalNominal", e => e.AnchuraSeccionalNominal = 0),
                I<Neumatico>("ConstruccionCarcasa fuera del enum", "ConstruccionCarcasa", e => e.ConstruccionCarcasa = (ConstruccionCarcasaNeumatico)99),
                I<Neumatico>("DiametroLLanta 0", "DiametroLLanta", e => e.DiametroLLanta = 0),
                I<Neumatico>("IndiceCarga 0", "IndiceCarga", e => e.IndiceCarga = 0),
                I<Neumatico>("IndiceVelocidad vacio", "IndiceVelocidad", e => e.IndiceVelocidad = string.Empty),
                I<Neumatico>("Modelo null", "Modelo", e => e.Modelo = null),
                I<Neumatico>("Tipo fuera del enum", "Tipo", e => e.Tipo = (TipoVehiculoNeumatico)99)),
            ["Pais"] = C(new ValidadorPais(), () => Crear.Pais(), NombreObligatorio<Pais>((e, v) => e.Nombre = v)),
            ["Partido"] = C(new ValidadorPartido(), () => Crear.Partido(), NombreObligatorio<Partido>((e, v) => e.Nombre = v)),
            ["PeriodicidadMantenimiento"] = C(new ValidadorPeriodicidadMantenimiento(), () => Crear.PeriodicidadMantenimiento(),
                I<PeriodicidadMantenimiento>("Anios 0", "Anios", e => e.Anios = 0),
                I<PeriodicidadMantenimiento>("Dias 0", "Dias", e => e.Dias = 0),
                I<PeriodicidadMantenimiento>("Kilometros 0", "Kilometros", e => e.Kilometros = 0),
                I<PeriodicidadMantenimiento>("Meses 0", "Meses", e => e.Meses = 0),
                I<PeriodicidadMantenimiento>("Sin ningun plazo", ValidadorPeriodicidadMantenimiento.PropiedadPlazos, e =>
                {
                    e.Kilometros = null;
                    e.Dias = null;
                    e.Meses = null;
                    e.Anios = null;
                }),
                I<PeriodicidadMantenimiento>("Por defecto con modelo", "ModeloVehiculo", e =>
                {
                    e.EsDefault = true;
                    e.ModeloVehiculo = Crear.ModeloVehiculo();
                })),
            ["Pieza"] = C(new ValidadorPieza(), () => Crear.Pieza(), TargetMantenimiento<Pieza>()),
            ["PresionNeumatico"] = C(new ValidadorPresionNeumatico(), () => Crear.PresionNeumatico(),
                I<PresionNeumatico>("RuedasDelanteras 0", "RuedasDelanteras", e => e.RuedasDelanteras = 0),
                I<PresionNeumatico>("RuedasTraseras 0", "RuedasTraseras", e => e.RuedasTraseras = 0)),
            ["Provincia"] = C(new ValidadorProvincia(), () => Crear.Provincia(), NombreObligatorio<Provincia>((e, v) => e.Nombre = v)),
            ["Reparador"] = C(new ValidadorReparador(), () => Crear.Reparador(), Persona<Reparador>()),
            ["Repuesto"] = C(new ValidadorRepuesto(), () => Crear.Repuesto(),
                I<Repuesto>("CodigoIdentificador null", "CodigoIdentificador", e => e.CodigoIdentificador = null),
                I<Repuesto>("CodigoIdentificador vacio", "CodigoIdentificador", e => e.CodigoIdentificador = string.Empty)),
            ["ServicioReparador"] = C(new ValidadorServicioReparador(), () => Crear.ServicioReparador(),
                I<ServicioReparador>("FechaInicio posterior a FechaFin", "FechaInicio", e => e.FechaInicio = e.FechaFin.AddDays(1)),
                I<ServicioReparador>("FechaFin anterior a FechaInicio", "FechaFin", e => e.FechaFin = e.FechaInicio.AddDays(-1)),
                I<ServicioReparador>("KilometrajeVehiculo 0", "KilometrajeVehiculo", e => e.KilometrajeVehiculo = 0)),
            ["Telefono"] = C(new ValidadorTelefono(), () => Crear.Telefono(),
                I<Telefono>("Numero null", "Numero", e => e.Numero = null),
                I<Telefono>("Numero vacio", "Numero", e => e.Numero = string.Empty),
                I<Telefono>("Numero con letras", "Numero", e => e.Numero = "4444-ABCD"),
                I<Telefono>("Numero con + en el medio", "Numero", e => e.Numero = "11+44445555"),
                I<Telefono>("Numero con separadores seguidos", "Numero", e => e.Numero = "11--4444"),
                I<Telefono>("Numero de mas de 20 caracteres", "Numero", e => e.Numero = "+54 9 11 4444-5555 12")),
            ["TipoCambio"] = C(new ValidadorTipoCambio(), () => Crear.TipoCambio(),
                I<TipoCambio>("CoeficienteCambio 0", "CoeficienteCambio", e => e.CoeficienteCambio = 0),
                I<TipoCambio>("Monedas iguales", "MonedaDestino", e =>
                {
                    e.MonedaOrigen = Crear.Moneda("ARS");
                    e.MonedaDestino = Crear.Moneda("ARS");
                })),
            ["TipoDocumento"] = C(new ValidadorTipoDocumento(), () => Crear.TipoDocumento(), TipoConDescripcion<TipoDocumento>((e, v) => e.Nombre = v, (e, v) => e.Descripcion = v)),
            ["TipoEntidadReparadora"] = C(new ValidadorTipoEntidadReparadora(), () => Crear.TipoEntidadReparadora(), TipoConDescripcion<TipoEntidadReparadora>((e, v) => e.Nombre = v, (e, v) => e.Descripcion = v)),
            ["TipoFuenteEnergia"] = C(new ValidadorTipoFuenteEnergia(), () => Crear.TipoFuenteEnergia(), TipoConDescripcion<TipoFuenteEnergia>((e, v) => e.Nombre = v, (e, v) => e.Descripcion = v)),
            ["TipoTelefono"] = C(new ValidadorTipoTelefono(), () => Crear.TipoTelefono(), TipoConDescripcion<TipoTelefono>((e, v) => e.Nombre = v, (e, v) => e.Descripcion = v)),
            ["UbicacionPieza"] = C(new ValidadorUbicacionPieza(), () => Crear.UbicacionPieza()),
            ["Usuario"] = C(new ValidadorUsuario(), () => Crear.Usuario(), Persona<Usuario>()),
        };

        public static TheoryData<string> Validadores => new(casos.Keys.OrderBy(k => k));

        public static TheoryData<string, string> Invalidaciones
        {
            get
            {
                var data = new TheoryData<string, string>();
                foreach (var (validador, caso) in casos.OrderBy(c => c.Key))
                {
                    foreach (var invalidacion in caso.Invalidaciones)
                    {
                        data.Add(validador, invalidacion.Descripcion);
                    }
                }

                return data;
            }
        }

        private static FluentValidation.Results.ValidationResult Validar(Caso caso, object entidad) => caso.Validador.Validate(new ValidationContext<object>(entidad));

        [Theory]
        [MemberData(nameof(Validadores))]
        public void Validar_EntidadValida_NoTieneErrores(string validador)
        {
            var caso = casos[validador];

            var resultado = Validar(caso, caso.CrearValido());

            Assert.True(resultado.IsValid, string.Join("; ", resultado.Errors));
        }

        [Theory]
        [MemberData(nameof(Invalidaciones))]
        public void Validar_ReglaViolada_ReportaErrorEnLaPropiedad(string validador, string invalidacion)
        {
            var caso = casos[validador];
            var regla = caso.Invalidaciones.Single(i => i.Descripcion == invalidacion);
            var entidad = caso.CrearValido();
            regla.Aplicar(entidad);

            var resultado = Validar(caso, entidad);

            Assert.False(resultado.IsValid);
            Assert.Contains(resultado.Errors, e => e.PropertyName == regla.Propiedad);
        }

        [Fact]
        public void Validar_ServicioReparador_MismaFechaDeInicioYFin_EsValido()
        {
            var servicio = Crear.ServicioReparador();
            servicio.FechaFin = servicio.FechaInicio;

            Assert.True(new ValidadorServicioReparador().Validate(servicio).IsValid);
        }

        [Fact]
        public void Validar_Automovil_SinModeloNiUsuario_EsValido()
        {
            //Las relaciones se asignan despues del alta ($ref), como en el resto de las entidades.
            var automovil = Crear.Automovil();
            automovil.ModeloVehiculo = null;
            automovil.Usuario = null;

            Assert.True(new ValidadorAutomovil().Validate(automovil).IsValid);
        }

        [Theory]
        [InlineData(10000L, null, null, null)]
        [InlineData(null, null, 6, null)]
        [InlineData(null, 15, null, null)]
        [InlineData(10000L, null, null, 1)]
        public void Validar_PeriodicidadMantenimiento_ConAlgunPlazo_EsValida(long? kilometros, int? dias, int? meses, int? anios)
        {
            //Km o tiempo, lo que ocurra primero: alcanza con uno de los plazos.
            var periodicidad = new PeriodicidadMantenimiento { Kilometros = kilometros, Dias = dias, Meses = meses, Anios = anios };

            Assert.True(new ValidadorPeriodicidadMantenimiento().Validate(periodicidad).IsValid);
        }

        [Fact]
        public void Validar_PeriodicidadMantenimiento_ConModeloSinSerPorDefecto_EsValida()
        {
            var periodicidad = Crear.PeriodicidadMantenimiento();
            periodicidad.ModeloVehiculo = Crear.ModeloVehiculo();

            Assert.True(new ValidadorPeriodicidadMantenimiento().Validate(periodicidad).IsValid);
        }

        [Theory]
        [InlineData("ARS", "USD", true)]
        [InlineData("ARS", null, true)]
        [InlineData(null, "USD", true)]
        [InlineData("USD", "USD", false)]
        public void Validar_TipoCambio_Monedas(string origen, string destino, bool valido)
        {
            //Las monedas se asignan de a una (por $ref): con una sola todavia no hay nada que comparar.
            var tipoCambio = Crear.TipoCambio();
            tipoCambio.MonedaOrigen = origen == null ? null : Crear.Moneda(origen);
            tipoCambio.MonedaDestino = destino == null ? null : Crear.Moneda(destino);

            var resultado = new ValidadorTipoCambio().Validate(tipoCambio);

            Assert.Equal(valido, resultado.IsValid);
            if (!valido)
            {
                Assert.Equal([ValidadorTipoCambio.MensajeMonedasIguales], resultado.Errors.Select(e => e.ErrorMessage));
            }
        }

        [Fact]
        public void Validar_Automovil_AnioFabricacion1891_EsValido()
        {
            var automovil = Crear.Automovil();
            automovil.AnioFabricacion = 1891;

            Assert.True(new ValidadorAutomovil().Validate(automovil).IsValid);
        }

        [Fact]
        public void Validar_TipoDocumento_DescripcionDe100CaracteresONull_EsValido()
        {
            Assert.True(new ValidadorTipoDocumento().Validate(new TipoDocumento { Nombre = "DNI", Descripcion = new string('x', 100) }).IsValid);
            Assert.True(new ValidadorTipoDocumento().Validate(new TipoDocumento { Nombre = "DNI" }).IsValid);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("1876")]
        [InlineData("11800")]
        [InlineData("B1876ABC")]
        public void Validar_Localidad_CPAOpcionalOConFormato_EsValida(string cpa)
        {
            //Las localidades iniciales no tienen codigo postal.
            var localidad = Crear.Localidad();
            localidad.CPA = cpa;

            Assert.True(new ValidadorLocalidad().Validate(localidad).IsValid);
        }

        [Theory]
        [InlineData("ABC123")]
        [InlineData("AB123CD")]
        [InlineData("ABC1234")]
        public void Validar_Automovil_PatenteConFormatoAceptado_EsValido(string patente)
        {
            var automovil = Crear.Automovil();
            automovil.Patente = patente;

            Assert.True(new ValidadorAutomovil().Validate(automovil).IsValid);
        }

        [Fact]
        public void Validar_Automovil_PatenteVacia_InformaSoloQueFalta()
        {
            var automovil = Crear.Automovil();
            automovil.Patente = string.Empty;

            var errores = new ValidadorAutomovil().Validate(automovil).Errors.Where(e => e.PropertyName == "Patente");

            Assert.DoesNotContain(errores, e => e.ErrorMessage == ValidadorAutomovil.MensajePatente);
        }

        [Theory]
        [InlineData("44445555")]
        [InlineData("+54 11 4444-5555")]
        [InlineData("011-4444-5555")]
        [InlineData("+598 2 123 4567")]
        public void Validar_Telefono_NumeroConFormatoAceptado_EsValido(string numero)
        {
            var telefono = Crear.Telefono();
            telefono.Numero = numero;

            Assert.True(new ValidadorTelefono().Validate(telefono).IsValid);
        }

        [Theory]
        [InlineData("DNI", "12.345.678", false)]
        [InlineData("DNI", "123456", false)]
        [InlineData("DNI", "123456789", false)]
        [InlineData("DNI", "1234567", true)]
        [InlineData("dni", "12345678", true)]
        [InlineData("Pasaporte", "AAB123456", true)]
        [InlineData(null, "12.345.678", true)]
        public void Validar_Persona_FormatoDelDocumentoSegunElTipo(string tipo, string numero, bool esValido)
        {
            //Solo el DNI tiene formato; sin tipo de documento no se puede controlar.
            var usuario = Crear.Usuario();
            usuario.NumeroDocumento = numero;
            usuario.TipoDocumento = tipo == null ? null : new TipoDocumento { Id = 1, Nombre = tipo };

            var resultado = new ValidadorUsuario().Validate(usuario);

            Assert.Equal(esValido, resultado.IsValid);
            if (!esValido)
            {
                Assert.Equal([ValidadorPersona.MensajeDni], resultado.Errors.Select(e => e.ErrorMessage));
            }
        }

        [Fact]
        public void Validar_Aceite_ViscosidadCero_EsValido()
        {
            var aceite = Crear.Aceite();
            aceite.ViscosidadSAEBajaTemperatura = 0;
            aceite.ViscosidadSAEAltaTemperatura = 0;

            Assert.True(new ValidadorAceite().Validate(aceite).IsValid);
        }

        [Fact]
        public void AlMenosUno_DeclaraSusPropiedadesEnOrden()
        {
            //El contrato OpenAPI publica la regla a partir de estas propiedades.
            var regla = new ValidadorAlMenosUno<PeriodicidadMantenimiento>(x => x.Kilometros, x => x.Dias, x => x.Meses, x => x.Anios);

            Assert.Equal(["Kilometros", "Dias", "Meses", "Anios"], regla.Propiedades);
        }

        [Fact]
        public void AlMenosUno_SoloAceptaPropiedadesDeLaEntidad()
        {
            Assert.Throws<ArgumentException>(() => new ValidadorAlMenosUno<PeriodicidadMantenimiento>(x => x.Kilometros, x => x.ModeloVehiculo.Id));
            Assert.Throws<ArgumentException>(() => new ValidadorAlMenosUno<PeriodicidadMantenimiento>(x => x.Kilometros));
        }
    }
}
