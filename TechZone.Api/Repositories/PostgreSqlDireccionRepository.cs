using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en PostgreSQL (Render) con Entity Framework Core. Recibe PostgreSqlDbContext.
public class PostgreSqlDireccionRepository : IDireccionRepository
{
    private readonly PostgreSqlDbContext _context;

    public PostgreSqlDireccionRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    // Solo las direcciones activas del usuario (las ocultas siguen existiendo para sus pedidos).
    private IQueryable<Direccion> DelUsuario(int usuarioId) =>
        _context.Direcciones.Where(d => d.UsuarioId == usuarioId && d.Activa);

    public async Task<IEnumerable<Direccion>> GetByUsuarioAsync(int usuarioId) =>
        await DelUsuario(usuarioId).AsNoTracking()
            .OrderByDescending(d => d.Predeterminada).ThenBy(d => d.Id)
            .ToListAsync();

    public Task<Direccion?> GetByIdAsync(int id, int usuarioId) =>
        DelUsuario(usuarioId).FirstOrDefaultAsync(d => d.Id == id);

    public Task<bool> UsadaEnPedidosAsync(int id) =>
        _context.Pedidos.AnyAsync(p => p.DireccionId == id);

    public async Task QuitarPredeterminadaAsync(int usuarioId, int? excepto = null)
    {
        var actuales = await DelUsuario(usuarioId)
            .Where(d => d.Predeterminada && d.Id != excepto)
            .ToListAsync();
        foreach (var d in actuales) d.Predeterminada = false;
        await _context.SaveChangesAsync();
    }

    public async Task<Direccion> AddAsync(Direccion direccion)
    {
        _context.Direcciones.Add(direccion);
        await _context.SaveChangesAsync();
        return direccion;
    }

    public async Task UpdateAsync(Direccion direccion)
    {
        // Si la entidad ya viene rastreada por EF basta con SaveChanges; si no, se adjunta.
        if (_context.Entry(direccion).State == EntityState.Detached)
            _context.Direcciones.Update(direccion);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Direccion direccion)
    {
        _context.Direcciones.Remove(direccion);
        await _context.SaveChangesAsync();
    }
}
