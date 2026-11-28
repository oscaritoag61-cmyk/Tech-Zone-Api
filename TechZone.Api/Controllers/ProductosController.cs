using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ApiControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    // Catálogo: productos activos, con filtro por categoría y búsqueda por nombre.
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> GetAll(
        [FromQuery] int? categoriaId, [FromQuery] string? buscar, [FromQuery] bool incluirInactivos = false)
    {
        return Ok(await _service.ObtenerTodosAsync(categoriaId, buscar, incluirInactivos && EsAdmin));
    }

    // Detalle de un producto.
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> GetById(int id)
    {
        var producto = await _service.ObtenerPorIdAsync(id, EsAdmin);
        if (producto is null)
            return NotFound(new { mensaje = $"No existe un producto con id {id}." });
        return Ok(producto);
    }

    // Crea un producto.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductoDto>> Create([FromBody] ProductoSaveDto dto)
    {
        var resultado = await _service.CrearAsync(dto);
        if (!resultado.Exito)
            return StatusCode(resultado.CodigoError, new { mensaje = resultado.Mensaje });
        return CreatedAtAction(nameof(GetById), new { id = resultado.Datos!.Id }, resultado.Datos);
    }

    // Edita un producto (también sirve para reactivarlo).
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> Update(int id, [FromBody] ProductoSaveDto dto)
    {
        return Responder(await _service.ActualizarAsync(id, dto));
    }

    // Desactiva un producto (borrado lógico).
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _service.DesactivarAsync(id))
            return NotFound(new { mensaje = $"No existe un producto con id {id}." });
        return NoContent();
    }
}
