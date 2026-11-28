namespace TechZone.Api.Models;

public class Pedido
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public int DireccionId { get; set; }
    public Direccion? Direccion { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    public List<DetallePedido> Detalles { get; set; } = new();
}
