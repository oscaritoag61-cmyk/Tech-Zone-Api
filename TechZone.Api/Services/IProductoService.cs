using TechZone.Api.DTOs;

namespace TechZone.Api.Services;

public interface IProductoService
{
    Task<IEnumerable<ProductoDto>> ObtenerTodosAsync(int? categoriaId, string? buscar, bool incluirInactivos);
    Task<ProductoDto?> ObtenerPorIdAsync(int id, bool esAdmin);
    Task<Resultado<ProductoDto>> CrearAsync(ProductoSaveDto dto);
    Task<Resultado<ProductoDto>> ActualizarAsync(int id, ProductoSaveDto dto);
    Task<bool> DesactivarAsync(int id);
}
