namespace TechZone.Api.Models;

public class Carrito
{
    public int Id { get; set; }
    public int UsuarioId { get; set; } // único: un carrito por usuario
    public Usuario? Usuario { get; set; }
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    public List<DetalleCarrito> Detalles { get; set; } = new();
}
