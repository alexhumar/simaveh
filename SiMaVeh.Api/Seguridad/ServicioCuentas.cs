using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Administracion de cuentas de acceso (ver <see cref="IServicioCuentas"/>).
    /// </summary>
    public class ServicioCuentas(
        UserManager<Cuenta> userManager,
        SiMaVehIdentidadContext contexto,
        IRepository<Usuario, long> usuarios,
        ICuentaActual cuentaActual,
        IValidadorSesion validadorSesion,
        IValidator<Usuario> validadorUsuario) : IServicioCuentas
    {
        /// <inheritdoc/>
        public async Task<CuentaDto> ADtoAsync(Cuenta cuenta)
        {
            var roles = (await userManager.GetRolesAsync(cuenta)).OrderBy(r => r, StringComparer.Ordinal).ToList();

            return new CuentaDto(cuenta.Id, cuenta.UserName, cuenta.Email, roles, cuenta.UsuarioId,
                await userManager.IsLockedOutAsync(cuenta), cuenta.DebeCambiarPassword);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<CuentaDto>> ListarAsync()
        {
            var resultado = new List<CuentaDto>();
            foreach (var cuenta in await userManager.Users.OrderBy(c => c.UserName).ToListAsync())
            {
                resultado.Add(await ADtoAsync(cuenta));
            }

            return resultado;
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<CuentaDto>> ObtenerAsync(long id)
        {
            var cuenta = await BuscarAsync(id);

            return cuenta == null ? ResultadoOperacion<CuentaDto>.NoEncontrada() : ResultadoOperacion<CuentaDto>.Exitosa(await ADtoAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<CuentaDto>> CrearAsync(SolicitudAltaCuenta solicitud)
        {
            var errores = new List<string>();
            if (string.IsNullOrWhiteSpace(solicitud?.Usuario)) errores.Add(MensajesSeguridad.UsuarioObligatorio);
            if (string.IsNullOrEmpty(solicitud?.Password)) errores.Add(MensajesSeguridad.PasswordObligatoria);
            ValidarRol(solicitud?.Rol, errores);
            await ValidarUsuarioVinculadoAsync(solicitud?.UsuarioId, null, errores);
            await ValidarVinculoAsync(solicitud?.Rol, solicitud?.UsuarioId, solicitud?.NuevoUsuario, errores);
            if (errores.Count > 0)
            {
                return ResultadoOperacion<CuentaDto>.Invalida(errores);
            }

            //El Usuario nuevo vive en otro contexto (dominio): si la cuenta no se crea, se borra (compensacion).
            var nuevoUsuario = await CrearUsuarioAsync(solicitud.NuevoUsuario);
            var cuenta = new Cuenta
            {
                UserName = solicitud.Usuario.Trim(),
                Email = Normalizar(solicitud.Email),
                UsuarioId = nuevoUsuario?.Id ?? solicitud.UsuarioId,
                DebeCambiarPassword = true
            };
            var resultado = await userManager.CreateAsync(cuenta, solicitud.Password);
            if (!resultado.Succeeded)
            {
                await DescartarUsuarioAsync(nuevoUsuario);
                return ResultadoOperacion<CuentaDto>.Invalida(Errores(resultado));
            }
            await userManager.AddToRoleAsync(cuenta, solicitud.Rol);

            return ResultadoOperacion<CuentaDto>.Exitosa(await ADtoAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<CuentaDto>> ModificarAsync(long id, SolicitudModificacionCuenta solicitud)
        {
            var cuenta = await BuscarAsync(id);
            if (cuenta == null)
            {
                return ResultadoOperacion<CuentaDto>.NoEncontrada();
            }

            var errores = new List<string>();
            ValidarRol(solicitud?.Rol, errores);
            await ValidarUsuarioVinculadoAsync(solicitud?.UsuarioId, cuenta.Id, errores);
            await ValidarVinculoAsync(solicitud?.Rol, solicitud?.UsuarioId, solicitud?.NuevoUsuario, errores);
            if (errores.Count > 0)
            {
                return ResultadoOperacion<CuentaDto>.Invalida(errores);
            }

            var rolesActuales = await userManager.GetRolesAsync(cuenta);
            var bloqueadaPorAdministrador = cuenta.LockoutEnd == DateTimeOffset.MaxValue;
            var cambiaRol = !rolesActuales.SequenceEqual([solicitud.Rol]);

            var dejaDeSerAdministradorActivo = await EsAdministradorActivoAsync(cuenta)
                && (solicitud.Rol != Roles.Administrador || solicitud.Bloqueada);
            if (dejaDeSerAdministradorActivo && await CantidadAdministradoresActivosAsync() <= 1)
            {
                return ResultadoOperacion<CuentaDto>.Invalida(MensajesSeguridad.UltimoAdministrador);
            }

            var nuevoUsuario = await CrearUsuarioAsync(solicitud.NuevoUsuario);
            var usuarioId = nuevoUsuario?.Id ?? solicitud.UsuarioId;
            var afectaSesion = cambiaRol || bloqueadaPorAdministrador != solicitud.Bloqueada || cuenta.UsuarioId != usuarioId;

            //Datos, roles y security stamp se guardan juntos o no se guarda nada. La estrategia de ejecucion envuelve la
            //transaccion porque el contexto usa EnableRetryOnFailure (un reintento repite la transaccion entera).
            var estrategia = contexto.Database.CreateExecutionStrategy();
            var resultado = await estrategia.ExecuteAsync(async () =>
            {
                await using var transaccion = await contexto.Database.BeginTransactionAsync();

                cuenta.Email = Normalizar(solicitud.Email);
                cuenta.UsuarioId = usuarioId;
                cuenta.LockoutEnabled = true;
                cuenta.LockoutEnd = solicitud.Bloqueada ? DateTimeOffset.MaxValue : null;
                var pasos = new List<Func<Task<IdentityResult>>> { () => userManager.UpdateAsync(cuenta) };
                if (cambiaRol)
                {
                    pasos.Add(() => userManager.RemoveFromRolesAsync(cuenta, rolesActuales));
                    pasos.Add(() => userManager.AddToRoleAsync(cuenta, solicitud.Rol));
                }
                if (afectaSesion)
                {
                    pasos.Add(() => userManager.UpdateSecurityStampAsync(cuenta));
                }

                foreach (var paso in pasos)
                {
                    var parcial = await paso();
                    if (!parcial.Succeeded)
                    {
                        //Sin Commit: la transaccion se revierte al liberarse.
                        return parcial;
                    }
                }

                await transaccion.CommitAsync();
                return IdentityResult.Success;
            });

            if (!resultado.Succeeded)
            {
                await DescartarUsuarioAsync(nuevoUsuario);
                return ResultadoOperacion<CuentaDto>.Invalida(Errores(resultado));
            }

            validadorSesion.Invalidar(cuenta.Id);
            return ResultadoOperacion<CuentaDto>.Exitosa(await ADtoAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion> RestablecerPasswordAsync(long id, SolicitudRestablecerPassword solicitud)
        {
            var cuenta = await BuscarAsync(id);
            if (cuenta == null)
            {
                return ResultadoOperacion.NoEncontrada();
            }
            if (string.IsNullOrEmpty(solicitud?.Password))
            {
                return ResultadoOperacion.Invalida(MensajesSeguridad.PasswordObligatoria);
            }

            //Se valida con la politica de contrasenas y se asigna el hash (no hacen falta tokens de restablecimiento).
            var errores = new List<string>();
            foreach (var validador in userManager.PasswordValidators)
            {
                errores.AddRange(Errores(await validador.ValidateAsync(userManager, cuenta, solicitud.Password)));
            }
            if (errores.Count > 0)
            {
                return ResultadoOperacion.Invalida(errores);
            }

            cuenta.PasswordHash = userManager.PasswordHasher.HashPassword(cuenta, solicitud.Password);
            cuenta.DebeCambiarPassword = true;
            cuenta.AccessFailedCount = 0;
            if (cuenta.LockoutEnd != DateTimeOffset.MaxValue)
            {
                cuenta.LockoutEnd = null;
            }
            //UpdateSecurityStampAsync tambien persiste los cambios anteriores.
            await userManager.UpdateSecurityStampAsync(cuenta);
            validadorSesion.Invalidar(cuenta.Id);

            return ResultadoOperacion.Exitosa();
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion> BorrarAsync(long id)
        {
            var cuenta = await BuscarAsync(id);
            if (cuenta == null)
            {
                return ResultadoOperacion.NoEncontrada();
            }
            if (cuentaActual.Id == cuenta.Id)
            {
                return ResultadoOperacion.Invalida(MensajesSeguridad.BorrarCuentaPropia);
            }
            if (await EsAdministradorActivoAsync(cuenta) && await CantidadAdministradoresActivosAsync() <= 1)
            {
                return ResultadoOperacion.Invalida(MensajesSeguridad.UltimoAdministrador);
            }

            await userManager.DeleteAsync(cuenta);
            validadorSesion.Invalidar(cuenta.Id);

            return ResultadoOperacion.Exitosa();
        }

        private Task<Cuenta> BuscarAsync(long id) => userManager.FindByIdAsync(id.ToString());

        private static string Normalizar(string email) => string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        private static IReadOnlyList<string> Errores(IdentityResult resultado) => resultado.Errors.Select(e => e.Description).ToList();

        /// <summary>
        /// Rol Usuario: tiene que quedar vinculada a un Usuario (existente o nuevo), no a ambos. El nuevo se valida con
        /// el validador del dominio.
        /// </summary>
        private async Task ValidarVinculoAsync(string rol, long? usuarioId, SolicitudNuevoUsuario nuevo, List<string> errores)
        {
            if (usuarioId != null && nuevo != null)
            {
                errores.Add(MensajesSeguridad.VinculoDoble);
                return;
            }
            if (rol == Roles.Usuario && usuarioId == null && nuevo == null)
            {
                errores.Add(MensajesSeguridad.RolUsuarioRequiereVinculo);
            }
            if (nuevo != null)
            {
                var validacion = await validadorUsuario.ValidateAsync(AUsuario(nuevo));
                errores.AddRange(validacion.Errors.Select(e => e.ErrorMessage));
            }
        }

        private async Task<Usuario> CrearUsuarioAsync(SolicitudNuevoUsuario nuevo)
        {
            if (nuevo == null)
            {
                return null;
            }

            var usuario = AUsuario(nuevo);
            await usuarios.AddAsync(usuario);
            return usuario;
        }

        private async Task DescartarUsuarioAsync(Usuario usuario)
        {
            if (usuario != null)
            {
                await usuarios.RemoveAsync(usuario);
            }
        }

        private static Usuario AUsuario(SolicitudNuevoUsuario nuevo) => new()
        {
            Nombre = nuevo.Nombre?.Trim(),
            Apellido = nuevo.Apellido?.Trim(),
            NumeroDocumento = nuevo.NumeroDocumento?.Trim()
        };

        private static void ValidarRol(string rol, List<string> errores)
        {
            if (!Roles.Todos.Contains(rol))
            {
                errores.Add(string.Format(MensajesSeguridad.RolInvalido, string.Join(", ", Roles.Todos)));
            }
        }

        private async Task ValidarUsuarioVinculadoAsync(long? usuarioId, long? cuentaId, List<string> errores)
        {
            if (usuarioId is not long id)
            {
                return;
            }
            if (await usuarios.FindAsync(id) == null)
            {
                errores.Add(string.Format(MensajesSeguridad.UsuarioInexistente, id));
            }
            else if (await userManager.Users.AnyAsync(c => c.UsuarioId == id && c.Id != cuentaId))
            {
                errores.Add(string.Format(MensajesSeguridad.UsuarioYaVinculado, id));
            }
        }

        private async Task<bool> EsAdministradorActivoAsync(Cuenta cuenta) =>
            !await userManager.IsLockedOutAsync(cuenta) && await userManager.IsInRoleAsync(cuenta, Roles.Administrador);

        private async Task<int> CantidadAdministradoresActivosAsync()
        {
            var activos = 0;
            foreach (var administrador in await userManager.GetUsersInRoleAsync(Roles.Administrador))
            {
                if (!await userManager.IsLockedOutAsync(administrador)) activos++;
            }

            return activos;
        }
    }
}
