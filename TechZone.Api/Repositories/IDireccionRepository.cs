using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

public interface IDireccionRepository
{
    Task<IEnumerable<Direccion>> GetByUsuarioAsync(int usuarioId);
    Task<Direccion?> GetByIdAsync(int id, int usuarioId);
    Task<bool> UsadaEnPedidosAsync(int id);
    Task QuitarPredeterminadaAsync(int usuarioId, int? excepto = null);
    Task<Direccion> AddAsync(Direccion direccion);
    Task UpdateAsync(Direccion direccion);
    Task DeleteAsync(Direccion direccion);
}
