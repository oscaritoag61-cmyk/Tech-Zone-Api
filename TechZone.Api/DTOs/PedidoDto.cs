using System.ComponentModel.DataAnnotations;
using TechZone.Api.Models;

namespace TechZone.Api.DTOs;

// Checkout: dirección y método de pago (simulado).
public class CrearPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una dirección de envío.")]
    public int DireccionId { get; set; }

    [Required(ErrorMessage = "Selecciona un método de pago (Tarjeta, Transferencia o ContraEntrega).")]
    public MetodoPago? MetodoPago { get; set; }
}

public class CambiarEstadoDto
{
    [Required(ErrorMessage = "Indica el nuevo estado.")]
    public EstadoPedido? Estado { get; set; }
}

public class DetallePedidoDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string ImagenUrl { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class PedidoDto
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DireccionDto? Direccion { get; set; }
    public List<DetallePedidoDto> Detalles { get; set; } = new();
    public int TotalArticulos { get; set; }

    public static PedidoDto DesdeModelo(Pedido p) => new()
    {
        Id = p.Id,
        Folio = p.Folio,
        UsuarioId = p.UsuarioId,
        Cliente = p.Usuario is null ? string.Empty : $"{p.Usuario.Nombre} {p.Usuario.Apellidos}",
        EmailCliente = p.Usuario?.Email ?? string.Empty,
        Fecha = p.Fecha,
        Subtotal = p.Subtotal,
        CostoEnvio = p.CostoEnvio,
        Total = p.Total,
        MetodoPago = p.MetodoPago.ToString(),
        Estado = p.Estado.ToString(),
        Direccion = p.Direccion is null ? null : DireccionDto.DesdeModelo(p.Direccion),
        Detalles = p.Detalles.Select(d => new DetallePedidoDto
        {
            Id = d.Id,
            ProductoId = d.ProductoId,
            NombreProducto = d.Producto?.Nombre ?? string.Empty,
            ImagenUrl = d.Producto?.ImagenUrl ?? string.Empty,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList(),
        TotalArticulos = p.Detalles.Sum(d => d.Cantidad)
    };
}

// Pantalla inicial del administrador.
public class ResumenDto
{
    public int TotalPedidos { get; set; }
    public decimal VentasTotales { get; set; }
    public List<ProductoDto> ProductosStockBajo { get; set; } = new();
}
