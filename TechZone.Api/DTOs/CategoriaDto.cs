using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;

namespace TechZone.Api.DTOs;

// Datos para crear o editar una categoría.
public class CategoriaSaveDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    public bool Activa { get; set; } = true;
}

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activa { get; set; }
    public int TotalProductos { get; set; }

    public static CategoriaDto DesdeModelo(Categoria c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Descripcion = c.Descripcion,
        Activa = c.Activa,
        TotalProductos = c.Productos.Count(p => p.Activo)
    };
}
