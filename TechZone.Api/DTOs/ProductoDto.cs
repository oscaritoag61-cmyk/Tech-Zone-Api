using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;
using TechZone.Api.Validation;

namespace TechZone.Api.DTOs;

// Datos para crear o editar un producto (solo administrador).
public class ProductoSaveDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 9999999, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Precio { get; set; }

    [Range(1, 100000, ErrorMessage = "El stock debe ser mayor a 0.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La URL de la imagen es obligatoria.")]
    [StringLength(500)]
    [ImagenUrl]
    public string ImagenUrl { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int CategoriaId { get; set; }

    public bool Activo { get; set; } = true;
}

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }

    public static ProductoDto DesdeModelo(Producto p) => new()
    {
        Id = p.Id,
        Nombre = p.Nombre,
        Descripcion = p.Descripcion,
        Precio = p.Precio,
        Stock = p.Stock,
        ImagenUrl = p.ImagenUrl,
        CategoriaId = p.CategoriaId,
        CategoriaNombre = p.Categoria?.Nombre ?? string.Empty,
        Activo = p.Activo,
        FechaAlta = p.FechaAlta
    };
}
