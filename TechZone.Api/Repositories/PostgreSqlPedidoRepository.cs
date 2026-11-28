using Microsoft.EntityFrameworkCore;
using TechZone.Api.Data;
using TechZone.Api.Models;

namespace TechZone.Api.Repositories;

// Persistencia en PostgreSQL (Render) con Entity Framework Core. Recibe PostgreSqlDbContext.
public class PostgreSqlPedidoRepository : IPedidoRepository
{
    private readonly PostgreSqlDbContext _context;

    public PostgreSqlPedidoRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    private IQueryable<Pedido> ConDetalles() => _context.Pedidos
        .Include(p => p.Usuario)
        .Include(p => p.Direccion)
        .Include(p => p.Detalles).ThenInclude(d => d.Producto);

    public async Task<IEnumerable<Pedido>> GetByUsuarioAsync(int usuarioId) =>
        await ConDetalles().AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();

    public async Task<IEnumerable<Pedido>> GetAllAsync(EstadoPedido? estado)
    {
        var consulta = ConDetalles().AsNoTracking();
        if (estado.HasValue)
            consulta = consulta.Where(p => p.Estado == estado.Value);
        return await consulta.OrderByDescending(p => p.Fecha).ToListAsync();
    }

    public Task<Pedido?> GetByIdAsync(int id) =>
        ConDetalles().FirstOrDefaultAsync(p => p.Id == id);

    public Task<int> ContarAsync() => _context.Pedidos.CountAsync();

    public async Task<decimal> VentasTotalesAsync() =>
        await _context.Pedidos.Where(p => p.Estado != EstadoPedido.Cancelado).SumAsync(p => (decimal?)p.Total) ?? 0;

    public async Task<Pedido> CrearDesdeCarritoAsync(Pedido pedido, Carrito carrito)
    {
        await using var transaccion = await _context.Database.BeginTransactionAsync();

        _context.Pedidos.Add(pedido);
        _context.DetallesCarrito.RemoveRange(carrito.Detalles);   // vacía el carrito
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _context.SaveChangesAsync();                       // también guarda el stock descontado

        await transaccion.CommitAsync();
        return pedido;
    }

    public Task GuardarCambiosAsync() => _context.SaveChangesAsync();
}
