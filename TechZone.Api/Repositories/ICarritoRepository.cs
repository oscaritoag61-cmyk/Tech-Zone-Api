using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

public interface ICarritoRepository
{
    // Carrito del usuario con sus productos; si no existe lo crea.
    Task<Carrito> GetOrCreateByUsuarioAsync(int usuarioId);
    Task GuardarAsync(Carrito carrito);
    Task EliminarDetalleAsync(Carrito carrito, DetalleCarrito detalle);
}
