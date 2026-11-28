namespace TechZone.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public Rol Rol { get; set; } = Rol.Cliente;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public bool Activo { get; set; } = true;

    // Relaciones: muchas Direcciones, un Carrito y muchos Pedidos
    public List<Direccion> Direcciones { get; set; } = new();
    public Carrito? Carrito { get; set; }
    public List<Pedido> Pedidos { get; set; } = new();
}
