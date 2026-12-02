using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;

// El carrito vive en la base de datos, por eso se conserva aunque el cliente cierre sesión.
// Cada operación devuelve el carrito completo con subtotal, envío y total recalculados.
public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _carritos;
    private readonly IProductoRepository _productos;

    public CarritoService(ICarritoRepository carritos, IProductoRepository productos)
    {
        _carritos = carritos;
        _productos = productos;
    }

    private static CarritoDto ADto(Carrito c) => CarritoDto.DesdeModelo(c);

    public async Task<CarritoDto> ObtenerAsync(int usuarioId) =>
        ADto(await _carritos.GetOrCreateByUsuarioAsync(usuarioId));

    public async Task<Resultado<CarritoDto>> AgregarAsync(int usuarioId, AgregarItemDto dto)
    {
        var producto = await _productos.GetByIdAsync(dto.ProductoId);
        if (producto is null)
            return Resultado<CarritoDto>.NoEncontrado("El producto no existe.");

        // Regla: un producto inactivo o con stock 0 no se puede comprar.
        if (!producto.Activo || producto.Categoria is { Activa: false })
            return Resultado<CarritoDto>.Invalido("Este producto no está disponible.");
        if (producto.Stock <= 0)
            return Resultado<CarritoDto>.Invalido("Producto agotado.");

        var carrito = await _carritos.GetOrCreateByUsuarioAsync(usuarioId);
        var existente = carrito.Detalles.FirstOrDefault(d => d.ProductoId == dto.ProductoId);
        var nuevaCantidad = (existente?.Cantidad ?? 0) + dto.Cantidad;

        // Regla: no se pueden agregar más unidades que el stock disponible.
        if (nuevaCantidad > producto.Stock)
        {
            var yaTiene = existente is null ? string.Empty : $" y ya tienes {existente.Cantidad} en tu carrito";
            return Resultado<CarritoDto>.Invalido($"Solo hay {producto.Stock} unidades disponibles{yaTiene}.");
        }

        if (existente is null)
            carrito.Detalles.Add(new DetalleCarrito { ProductoId = producto.Id, Cantidad = dto.Cantidad });
        else
            existente.Cantidad = nuevaCantidad;

        await _carritos.GuardarAsync(carrito);
        return Resultado<CarritoDto>.Ok(ADto(carrito));
    }

    public async Task<Resultado<CarritoDto>> ActualizarAsync(int usuarioId, int itemId, ActualizarItemDto dto)
    {
        var carrito = await _carritos.GetOrCreateByUsuarioAsync(usuarioId);
        var detalle = carrito.Detalles.FirstOrDefault(d => d.Id == itemId);
        if (detalle is null)
            return Resultado<CarritoDto>.NoEncontrado("El producto no está en tu carrito.");

        // Regla: no se permiten productos inactivos (sí se pueden quitar del carrito).
        if (!detalle.Producto!.Activo || detalle.Producto.Categoria is { Activa: false })
            return Resultado<CarritoDto>.Invalido("Este producto no está disponible.");

        if (dto.Cantidad > detalle.Producto.Stock)
            return Resultado<CarritoDto>.Invalido($"Solo hay {detalle.Producto.Stock} unidades disponibles.");

        detalle.Cantidad = dto.Cantidad;
        await _carritos.GuardarAsync(carrito);
        return Resultado<CarritoDto>.Ok(ADto(carrito));
    }

    public async Task<Resultado<CarritoDto>> EliminarAsync(int usuarioId, int itemId)
    {
        var carrito = await _carritos.GetOrCreateByUsuarioAsync(usuarioId);
        var detalle = carrito.Detalles.FirstOrDefault(d => d.Id == itemId);
        if (detalle is null)
            return Resultado<CarritoDto>.NoEncontrado("El producto no está en tu carrito.");

        await _carritos.EliminarDetalleAsync(carrito, detalle);
        return Resultado<CarritoDto>.Ok(ADto(carrito));
    }
}
