using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;
using TechZone.Api.Services;

namespace TechZone.Api.DTOs;

public class AgregarItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Producto inválido.")]
    public int ProductoId { get; set; }

    [Range(1, 1000, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; } = 1;
}

public class ActualizarItemDto
{
    [Range(1, 1000, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; }
}

public class DetalleCarritoDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ImagenUrl { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    // False si el producto o su categoría se desactivó, o ya no hay stock suficiente.
    public bool Disponible { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

// Carrito con los totales ya calculados por la API.
public class CarritoDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public List<DetalleCarritoDto> Items { get; set; } = new();
    public int TotalArticulos { get; set; }
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }

    public static CarritoDto DesdeModelo(Carrito c)
    {
        var items = c.Detalles.OrderBy(d => d.Id).Select(d => new DetalleCarritoDto
        {
            Id = d.Id,
            ProductoId = d.ProductoId,
            Nombre = d.Producto!.Nombre,
            ImagenUrl = d.Producto.ImagenUrl,
            Precio = d.Producto.Precio,
            Stock = d.Producto.Stock,
            Disponible = d.Producto.Activo && d.Producto.Categoria is not { Activa: false }
                && d.Producto.Stock >= d.Cantidad,
            Cantidad = d.Cantidad,
            Subtotal = d.Producto.Precio * d.Cantidad
        }).ToList();

        var subtotal = items.Sum(i => i.Subtotal);
        var envio = ReglasNegocio.CalcularEnvio(subtotal);
        return new CarritoDto
        {
            Id = c.Id,
            UsuarioId = c.UsuarioId,
            FechaActualizacion = c.FechaActualizacion,
            Items = items,
            TotalArticulos = items.Sum(i => i.Cantidad),
            Subtotal = subtotal,
            CostoEnvio = envio,
            Total = subtotal + envio
        };
    }
}
