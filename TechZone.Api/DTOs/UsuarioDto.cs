using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;

namespace TechZone.Api.DTOs;

// Datos del usuario que se envían al frontend (nunca incluye el PasswordHash).
public class UsuarioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }

    public static UsuarioDto DesdeModelo(Usuario u) => new()
    {
        Id = u.Id,
        Nombre = u.Nombre,
        Apellidos = u.Apellidos,
        Email = u.Email,
        Telefono = u.Telefono,
        Rol = u.Rol.ToString(),
        FechaRegistro = u.FechaRegistro,
        Activo = u.Activo
    };
}

// Datos que el cliente puede editar de su perfil (el correo no se cambia).
public class PerfilUpdateDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(120)]
    public string Apellidos { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos.")]
    public string Telefono { get; set; } = string.Empty;
}
