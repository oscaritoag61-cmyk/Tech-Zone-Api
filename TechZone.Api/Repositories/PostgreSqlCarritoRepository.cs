using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en PostgreSQL (Render) con Entity Framework Core. Recibe PostgreSqlDbContext.
public class PostgreSqlCarritoRepository : ICarritoRepository
{
    private readonly PostgreSqlDbContext _context;

    public PostgreSqlCarritoRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    public async Task<Carrito> GetOrCreateByUsuarioAsync(int usuarioId)
    {
        var carrito = await _context.Carritos
            .Include(c => c.Detalles).ThenInclude(d => d.Producto).ThenInclude(p => p!.Categoria)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

        if (carrito is null)
        {
            carrito = new Carrito { UsuarioId = usuarioId };
            _context.Carritos.Add(carrito);
            await _context.SaveChangesAsync();
        }
        return carrito;
    }

    public async Task GuardarAsync(Carrito carrito)
    {
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        // Carga el Producto de los renglones recién agregados.
        foreach (var d in carrito.Detalles.Where(d => d.Producto is null))
            await _context.Entry(d).Reference(x => x.Producto).LoadAsync();
    }

    public async Task EliminarDetalleAsync(Carrito carrito, DetalleCarrito detalle)
    {
        carrito.Detalles.Remove(detalle);
        _context.DetallesCarrito.Remove(detalle);
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
