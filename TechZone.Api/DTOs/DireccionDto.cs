using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;

namespace TechZone.Api.DTOs;

// Datos para registrar o editar una dirección de envío.
public class DireccionSaveDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "La calle es obligatoria.")]
    [StringLength(150)]
    public string Calle { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "El número exterior es obligatorio.")]
    [StringLength(10)]
    public string NumeroExterior { get; set; } = string.Empty;

    [StringLength(10)]
    public string? NumeroInterior { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "La colonia es obligatoria.")]
    [StringLength(100)]
    public string Colonia { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(100)]
    public string Ciudad { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "El estado es obligatorio.")]
    [StringLength(100)]
    public string Estado { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "El código postal es obligatorio.")]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "El código postal debe tener 5 dígitos.")]
    public string CodigoPostal { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Referencias { get; set; }

    public bool Predeterminada { get; set; }
}

public class DireccionDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string? Referencias { get; set; }
    public bool Predeterminada { get; set; }

    public static DireccionDto DesdeModelo(Direccion d) => new()
    {
        Id = d.Id,
        UsuarioId = d.UsuarioId,
        Calle = d.Calle,
        NumeroExterior = d.NumeroExterior,
        NumeroInterior = d.NumeroInterior,
        Colonia = d.Colonia,
        Ciudad = d.Ciudad,
        Estado = d.Estado,
        CodigoPostal = d.CodigoPostal,
        Referencias = d.Referencias,
        Predeterminada = d.Predeterminada
    };
}
