using Microsoft.AspNetCore.Identity;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Mensajes de error de ASP.NET Identity en espanol (los que pueden llegar al usuario).
    /// </summary>
    public class DescriptorErroresIdentidad : IdentityErrorDescriber
    {
        /// <inheritdoc/>
        public override IdentityError DuplicateUserName(string userName) =>
            Error(nameof(DuplicateUserName), $"Ya existe una cuenta con el usuario '{userName}'.");

        /// <inheritdoc/>
        public override IdentityError DuplicateEmail(string email) =>
            Error(nameof(DuplicateEmail), $"Ya existe una cuenta con el email '{email}'.");

        /// <inheritdoc/>
        public override IdentityError InvalidUserName(string userName) =>
            Error(nameof(InvalidUserName), $"El usuario '{userName}' no es válido: solo letras, números y los caracteres -._@+");

        /// <inheritdoc/>
        public override IdentityError InvalidEmail(string email) =>
            Error(nameof(InvalidEmail), $"El email '{email}' no es válido.");

        /// <inheritdoc/>
        public override IdentityError PasswordMismatch() =>
            Error(nameof(PasswordMismatch), "La contraseña actual no es correcta.");

        /// <inheritdoc/>
        public override IdentityError PasswordTooShort(int length) =>
            Error(nameof(PasswordTooShort), $"La contraseña debe tener al menos {length} caracteres.");

        /// <inheritdoc/>
        public override IdentityError PasswordRequiresDigit() =>
            Error(nameof(PasswordRequiresDigit), "La contraseña debe tener al menos un número.");

        /// <inheritdoc/>
        public override IdentityError PasswordRequiresLower() =>
            Error(nameof(PasswordRequiresLower), "La contraseña debe tener al menos una minúscula.");

        /// <inheritdoc/>
        public override IdentityError PasswordRequiresUpper() =>
            Error(nameof(PasswordRequiresUpper), "La contraseña debe tener al menos una mayúscula.");

        /// <inheritdoc/>
        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Error(nameof(PasswordRequiresNonAlphanumeric), "La contraseña debe tener al menos un símbolo (ni letra ni número).");

        /// <inheritdoc/>
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Error(nameof(PasswordRequiresUniqueChars), $"La contraseña debe tener al menos {uniqueChars} caracteres distintos.");

        /// <inheritdoc/>
        public override IdentityError UserAlreadyInRole(string role) =>
            Error(nameof(UserAlreadyInRole), $"La cuenta ya tiene el rol '{role}'.");

        private static IdentityError Error(string codigo, string descripcion) => new() { Code = codigo, Description = descripcion };
    }
}
