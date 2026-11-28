using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en PostgreSQL (Render) con Entity Framework Core. Recibe PostgreSqlDbContext.
public class PostgreSqlUsuarioRepository : IUsuarioRepository
{
    private readonly PostgreSqlDbContext _context;

    public PostgreSqlUsuarioRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> GetByIdAsync(int id) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> GetByEmailAsync(string email) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> ExisteEmailAsync(string email) =>
        _context.Usuarios.AnyAsync(u => u.Email == email);

    public async Task<Usuario> AddAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task UpdateAsync(Usuario usuario)
    {
        // Si la entidad ya viene rastreada por EF basta con SaveChanges; si no, se adjunta.
        if (_context.Entry(usuario).State == EntityState.Detached)
            _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }
}
