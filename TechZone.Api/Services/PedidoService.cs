using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;
// Servicio de pedidos: crea el pedido desde el carrito, descuenta stock y controla los cambios de estado.
public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidos;
    private readonly ICarritoRepository _carritos;
    private readonly IDireccionRepository _direcciones;
    private readonly IProductoRepository _productos;

    public PedidoService(IPedidoRepository pedidos, ICarritoRepository carritos, IDireccionRepository direcciones,
        IProductoRepository productos)
    {
        _pedidos = pedidos;
        _carritos = carritos;
        _direcciones = direcciones;
        _productos = productos;
    }

    // Flujo permitido: Pendiente → Pagado → Enviado → Entregado, o Cancelado (si no se ha entregado).
    public static readonly Dictionary<EstadoPedido, EstadoPedido[]> Transiciones = new()
    {
        [EstadoPedido.Pendiente] = new[] { EstadoPedido.Pagado, EstadoPedido.Cancelado },
        [EstadoPedido.Pagado] = new[] { EstadoPedido.Enviado, EstadoPedido.Cancelado },
        [EstadoPedido.Enviado] = new[] { EstadoPedido.Entregado, EstadoPedido.Cancelado },
        [EstadoPedido.Entregado] = Array.Empty<EstadoPedido>(),
        [EstadoPedido.Cancelado] = Array.Empty<EstadoPedido>()
    };

    // Checkout: valida dirección, carrito y stock; crea el pedido con los precios de este momento,
    // descuenta el stock y vacía el carrito (todo en una transacción).
    public async Task<Resultado<PedidoDto>> CrearAsync(int usuarioId, CrearPedidoDto dto)
    {
        var direccion = await _direcciones.GetByIdAsync(dto.DireccionId, usuarioId);
        if (direccion is null)
            return Resultado<PedidoDto>.Invalido("La dirección seleccionada no es válida.");

        var carrito = await _carritos.GetOrCreateByUsuarioAsync(usuarioId);
        if (carrito.Detalles.Count == 0)
            return Resultado<PedidoDto>.Invalido("Tu carrito está vacío.");

        var pedido = new Pedido
        {
            Folio = $"TZ-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(0, 1000000):D6}",
            UsuarioId = usuarioId,
            DireccionId = direccion.Id,
            Fecha = DateTime.UtcNow,
            MetodoPago = dto.MetodoPago!.Value,
            Estado = EstadoPedido.Pendiente
        };

        foreach (var item in carrito.Detalles)
        {
            var producto = item.Producto!;
            if (!producto.Activo)
                return Resultado<PedidoDto>.Invalido($"\"{producto.Nombre}\" ya no está disponible. Quítalo de tu carrito.");
            if (producto.Stock < item.Cantidad)
                return Resultado<PedidoDto>.Invalido(
                    $"Stock insuficiente de \"{producto.Nombre}\": quedan {producto.Stock} y pediste {item.Cantidad}.");

            producto.Stock -= item.Cantidad; // descuenta stock
            pedido.Detalles.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio, // precio congelado al momento de comprar
                Subtotal = producto.Precio * item.Cantidad
            });
        }

        pedido.Subtotal = pedido.Detalles.Sum(d => d.Subtotal);
        pedido.CostoEnvio = ReglasNegocio.CalcularEnvio(pedido.Subtotal);
        pedido.Total = pedido.Subtotal + pedido.CostoEnvio;

        await _pedidos.CrearDesdeCarritoAsync(pedido, carrito);

        var creado = await _pedidos.GetByIdAsync(pedido.Id);
        return Resultado<PedidoDto>.Ok(PedidoDto.DesdeModelo(creado!));
    }

    public async Task<IEnumerable<PedidoDto>> ObtenerDelUsuarioAsync(int usuarioId) =>
        (await _pedidos.GetByUsuarioAsync(usuarioId)).Select(PedidoDto.DesdeModelo);

    public async Task<PedidoDto?> ObtenerPorIdAsync(int id, int usuarioId, bool esAdmin)
    {
        var pedido = await _pedidos.GetByIdAsync(id);
        // Un cliente solo puede ver SUS pedidos.
        if (pedido is null || (!esAdmin && pedido.UsuarioId != usuarioId)) return null;
        return PedidoDto.DesdeModelo(pedido);
    }

    // El cliente solo puede cancelar mientras el pedido esté "Pendiente". Se devuelve el stock.
    public async Task<Resultado<PedidoDto>> CancelarAsync(int id, int usuarioId)
    {
        var pedido = await _pedidos.GetByIdAsync(id);
        if (pedido is null || pedido.UsuarioId != usuarioId)
            return Resultado<PedidoDto>.NoEncontrado($"No existe un pedido con id {id}.");
        if (pedido.Estado != EstadoPedido.Pendiente)
            return Resultado<PedidoDto>.Invalido($"Solo puedes cancelar pedidos pendientes (este está {pedido.Estado}).");

        DevolverStock(pedido);
        pedido.Estado = EstadoPedido.Cancelado;
        await _pedidos.GuardarCambiosAsync();
        return Resultado<PedidoDto>.Ok(PedidoDto.DesdeModelo(pedido));
    }

    public async Task<IEnumerable<PedidoDto>> ObtenerTodosAsync(EstadoPedido? estado) =>
        (await _pedidos.GetAllAsync(estado)).Select(PedidoDto.DesdeModelo);

    public async Task<Resultado<PedidoDto>> CambiarEstadoAsync(int id, EstadoPedido nuevoEstado)
    {
        var pedido = await _pedidos.GetByIdAsync(id);
        if (pedido is null)
            return Resultado<PedidoDto>.NoEncontrado($"No existe un pedido con id {id}.");

        if (!Transiciones[pedido.Estado].Contains(nuevoEstado))
            return Resultado<PedidoDto>.Invalido($"No se puede pasar de {pedido.Estado} a {nuevoEstado}.");

        if (nuevoEstado == EstadoPedido.Cancelado) DevolverStock(pedido);
        pedido.Estado = nuevoEstado;
        await _pedidos.GuardarCambiosAsync();
        return Resultado<PedidoDto>.Ok(PedidoDto.DesdeModelo(pedido));
    }

    public async Task<ResumenDto> ObtenerResumenAsync()
    {
        return new ResumenDto
        {
            TotalPedidos = await _pedidos.ContarAsync(),
            VentasTotales = await _pedidos.VentasTotalesAsync(),
            ProductosStockBajo = (await _productos.GetStockBajoAsync(ReglasNegocio.StockBajo))
                .Select(ProductoDto.DesdeModelo).ToList()
        };
    }

    private static void DevolverStock(Pedido pedido)
    {
        foreach (var d in pedido.Detalles) d.Producto!.Stock += d.Cantidad;
    }
}
