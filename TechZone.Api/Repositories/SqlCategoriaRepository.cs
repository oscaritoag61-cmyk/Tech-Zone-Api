using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en SQL Server (local) con Entity Framework Core. Recibe AppDbContext.
public class SqlCategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public SqlCategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> GetAllAsync(bool incluirInactivas)
    {
        var consulta = _context.Categorias.Include(c => c.Productos).AsNoTracking();
        if (!incluirInactivas)
            consulta = consulta.Where(c => c.Activa);
        return await consulta.OrderBy(c => c.Nombre).ToListAsync();
    }

    public Task<Categoria?> GetByIdAsync(int id) =>
        _context.Categorias.Include(c => c.Productos).FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null) =>
        _context.Categorias.AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower() && c.Id != excluirId);

    public async Task<Categoria> AddAsync(Categoria categoria)
    {
        categoria.Id = 0; // Lo genera la base de datos.
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task UpdateAsync(Categoria categoria)
    {
        // Si la entidad ya viene rastreada por EF basta con SaveChanges; si no, se adjunta.
        if (_context.Entry(categoria).State == EntityState.Detached)
            _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
    }
}
