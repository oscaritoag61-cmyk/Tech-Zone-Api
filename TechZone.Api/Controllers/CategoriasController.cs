using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ApiControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    // Lista las categorías activas. El admin puede pedir también las inactivas (?incluirInactivas=true).
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAll([FromQuery] bool incluirInactivas = false)
    {
        return Ok(await _service.ObtenerTodasAsync(incluirInactivas && EsAdmin));
    }

    // Crea una categoría.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaDto>> Create([FromBody] CategoriaSaveDto dto)
    {
        return Responder(await _service.CrearAsync(dto), StatusCodes.Status201Created);
    }

    // Edita una categoría (también sirve para reactivarla).
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> Update(int id, [FromBody] CategoriaSaveDto dto)
    {
        return Responder(await _service.ActualizarAsync(id, dto));
    }

    // Desactiva una categoría (borrado lógico).
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _service.DesactivarAsync(id))
            return NotFound(new { mensaje = $"No existe una categoría con id {id}." });
        return NoContent();
    }
}
