using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en SQL Server (local) con Entity Framework Core. Recibe AppDbContext.
public class SqlProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public SqlProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Producto>> GetAllAsync(int? categoriaId, string? buscar, bool incluirInactivos)
    {
        var consulta = _context.Productos.Include(p => p.Categoria).AsNoTracking();

        if (!incluirInactivos)
            consulta = consulta.Where(p => p.Activo && p.Categoria!.Activa);

        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);

        // Contains se traduce a LIKE '%texto%'; en SQL Server no distingue mayúsculas/minúsculas.
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(texto));
        }

        return await consulta.OrderBy(p => p.Nombre).ToListAsync();
    }

    public Task<Producto?> GetByIdAsync(int id) =>
        _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Producto>> GetStockBajoAsync(int limite) =>
        await _context.Productos.Include(p => p.Categoria).AsNoTracking()
            .Where(p => p.Activo && p.Stock <= limite)
            .OrderBy(p => p.Stock)
            .ToListAsync();

    public async Task<Producto> AddAsync(Producto producto)
    {
        producto.Id = 0;
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    public async Task UpdateAsync(Producto producto)
    {
        // Si la entidad ya viene rastreada por EF basta con SaveChanges; si no, se adjunta.
        if (_context.Entry(producto).State == EntityState.Detached)
            _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
    }
}
