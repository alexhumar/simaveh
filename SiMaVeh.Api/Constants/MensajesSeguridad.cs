namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Mensajes de error de la sesion y de la administracion de cuentas.
    /// </summary>
    public static class MensajesSeguridad
    {
        public const string CredencialesInvalidas = "Usuario o contraseña incorrectos.";
        public const string FaltanCredenciales = "Ingresar usuario y contraseña.";
        public const string FaltanPasswords = "Ingresar la contraseña actual y la nueva.";
        public const string UsuarioObligatorio = "El usuario es obligatorio.";
        public const string PasswordObligatoria = "La contraseña es obligatoria.";
        public const string RolInvalido = "El rol debe ser uno de: {0}.";
        public const string UsuarioInexistente = "No existe el Usuario {0}.";
        public const string UsuarioYaVinculado = "El Usuario {0} ya está vinculado a otra cuenta.";
        public const string UltimoAdministrador = "Tiene que quedar al menos un administrador activo.";
        public const string BorrarCuentaPropia = "No se puede borrar la cuenta propia.";
        public const string CuentaSinUsuarioVinculado = "La cuenta no está vinculada a un Usuario: pedile a un administrador que la vincule.";
        public const string RolUsuarioRequiereVinculo = "Una cuenta con rol Usuario tiene que estar vinculada a un Usuario existente o a uno nuevo.";
        public const string VinculoDoble = "Indicar un Usuario existente o uno nuevo, no ambos.";
        public const string DemasiadosIntentos = "Demasiados intentos de inicio de sesión. Esperá un momento y volvé a intentar.";
        public const string FaltaTokenRefresco = "Falta el token de refresco.";
        public const string SesionVencida = "La sesión venció o ya no es válida: iniciá sesión de nuevo.";
    }
}
