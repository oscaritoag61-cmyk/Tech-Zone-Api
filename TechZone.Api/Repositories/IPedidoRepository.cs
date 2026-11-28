using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

public interface IPedidoRepository
{
    Task<IEnumerable<Pedido>> GetByUsuarioAsync(int usuarioId);
    Task<IEnumerable<Pedido>> GetAllAsync(EstadoPedido? estado);
    Task<Pedido?> GetByIdAsync(int id);
    Task<int> ContarAsync();
    Task<decimal> VentasTotalesAsync();

    // Guarda el pedido nuevo y vacía el carrito en una sola transacción.
    Task<Pedido> CrearDesdeCarritoAsync(Pedido pedido, Carrito carrito);
    Task GuardarCambiosAsync();
}
