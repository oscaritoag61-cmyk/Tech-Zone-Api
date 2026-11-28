using System.ComponentModel.DataAnnotations;

namespace TechZone.Api.DTOs;

// Credenciales de inicio de sesión.
public class LoginDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}

// Respuesta de login y registro: el token JWT y los datos del usuario.
public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UsuarioDto Usuario { get; set; } = new();
}
