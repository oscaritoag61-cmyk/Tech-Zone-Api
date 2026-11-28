using TechZone.Api.DTOs;
using TechZone.Api.Models;

namespace TechZone.Api.Services;

public interface IPedidoService
{
    Task<Resultado<PedidoDto>> CrearAsync(int usuarioId, CrearPedidoDto dto);
    Task<IEnumerable<PedidoDto>> ObtenerDelUsuarioAsync(int usuarioId);
    Task<PedidoDto?> ObtenerPorIdAsync(int id, int usuarioId, bool esAdmin);
    Task<Resultado<PedidoDto>> CancelarAsync(int id, int usuarioId);

    // Administrador
    Task<IEnumerable<PedidoDto>> ObtenerTodosAsync(EstadoPedido? estado);
    Task<Resultado<PedidoDto>> CambiarEstadoAsync(int id, EstadoPedido nuevoEstado);
    Task<ResumenDto> ObtenerResumenAsync();
}
