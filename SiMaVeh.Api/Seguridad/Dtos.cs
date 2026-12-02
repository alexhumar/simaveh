using System;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Credenciales para iniciar sesion.
    /// </summary>
    public record SolicitudLogin(string Usuario, string Password);

    /// <summary>
    /// Datos publicos de una cuenta.
    /// </summary>
    public record CuentaDto(
        long Id,
        string Usuario,
        string Email,
        IReadOnlyList<string> Roles,
        long? UsuarioId,
        bool Bloqueada,
        bool DebeCambiarPassword);

    /// <summary>
    /// Resultado de un inicio de sesion correcto.
    /// </summary>
    public record RespuestaLogin(string Token, DateTimeOffset ExpiraEn, CuentaDto Cuenta);

    /// <summary>
    /// Cambio de la contrasena propia.
    /// </summary>
    public record SolicitudCambioPassword(string PasswordActual, string PasswordNueva);

    /// <summary>
    /// Alta de una cuenta (la hace un administrador).
    /// </summary>
    public record SolicitudAltaCuenta(string Usuario, string Email, string Password, string Rol, long? UsuarioId);

    /// <summary>
    /// Modificacion de una cuenta (la hace un administrador).
    /// </summary>
    public record SolicitudModificacionCuenta(string Email, string Rol, bool Bloqueada, long? UsuarioId);

    /// <summary>
    /// Restablecimiento de la contrasena de una cuenta (lo hace un administrador).
    /// </summary>
    public record SolicitudRestablecerPassword(string Password);
}
