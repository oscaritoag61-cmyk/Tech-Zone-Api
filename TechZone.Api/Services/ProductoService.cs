using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productos;
    private readonly ICategoriaRepository _categorias;

    public ProductoService(IProductoRepository productos, ICategoriaRepository categorias)
    {
        _productos = productos;
        _categorias = categorias;
    }

    public async Task<IEnumerable<ProductoDto>> ObtenerTodosAsync(int? categoriaId, string? buscar, bool incluirInactivos) =>
        (await _productos.GetAllAsync(categoriaId, buscar, incluirInactivos)).Select(ProductoDto.DesdeModelo);

    public async Task<ProductoDto?> ObtenerPorIdAsync(int id, bool esAdmin)
    {
        var producto = await _productos.GetByIdAsync(id);
        if (producto is null) return null;

        // Un visitante o cliente no puede ver productos desactivados.
        if (!esAdmin && (!producto.Activo || producto.Categoria is { Activa: false })) return null;

        return ProductoDto.DesdeModelo(producto);
    }

    public async Task<Resultado<ProductoDto>> CrearAsync(ProductoSaveDto dto)
    {
        var categoria = await _categorias.GetByIdAsync(dto.CategoriaId);
        if (categoria is null)
            return Resultado<ProductoDto>.Invalido("La categoría no existe.");

        var producto = new Producto { FechaAlta = DateTime.UtcNow };
        Copiar(dto, producto);
        producto.Categoria = categoria;
        await _productos.AddAsync(producto);
        return Resultado<ProductoDto>.Ok(ProductoDto.DesdeModelo(producto));
    }

    public async Task<Resultado<ProductoDto>> ActualizarAsync(int id, ProductoSaveDto dto)
    {
        var producto = await _productos.GetByIdAsync(id);
        if (producto is null)
            return Resultado<ProductoDto>.NoEncontrado($"No existe un producto con id {id}.");

        var categoria = await _categorias.GetByIdAsync(dto.CategoriaId);
        if (categoria is null)
            return Resultado<ProductoDto>.Invalido("La categoría no existe.");

        Copiar(dto, producto);
        producto.Categoria = categoria; // así el DTO devuelve el nombre correcto si cambió de categoría
        await _productos.UpdateAsync(producto);
        return Resultado<ProductoDto>.Ok(ProductoDto.DesdeModelo(producto));
    }

    // Borrado lógico: los pedidos anteriores siguen apuntando al producto.
    public async Task<bool> DesactivarAsync(int id)
    {
        var producto = await _productos.GetByIdAsync(id);
        if (producto is null) return false;

        producto.Activo = false;
        await _productos.UpdateAsync(producto);
        return true;
    }

    private static void Copiar(ProductoSaveDto dto, Producto producto)
    {
        producto.Nombre = dto.Nombre.Trim();
        producto.Descripcion = dto.Descripcion.Trim();
        producto.Precio = dto.Precio;
        producto.Stock = dto.Stock;
        producto.ImagenUrl = dto.ImagenUrl.Trim();
        producto.CategoriaId = dto.CategoriaId;
        producto.Activo = dto.Activo;
    }
}
