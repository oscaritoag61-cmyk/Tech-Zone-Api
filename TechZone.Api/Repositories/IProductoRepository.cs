using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

public interface IProductoRepository
{
    Task<IEnumerable<Producto>> GetAllAsync(int? categoriaId, string? buscar, bool incluirInactivos);
    Task<Producto?> GetByIdAsync(int id);
    Task<IEnumerable<Producto>> GetStockBajoAsync(int limite);
    Task<Producto> AddAsync(Producto producto);
    Task UpdateAsync(Producto producto);
}
