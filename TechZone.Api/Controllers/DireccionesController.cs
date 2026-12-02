using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Authorize(Roles = "Cliente")]
[Route("api/direcciones")]
public class DireccionesController : ApiControllerBase
{
    private readonly IDireccionService _service;

    public DireccionesController(IDireccionService service)
    {
        _service = service;
    }

    // Direcciones del usuario autenticado (la predeterminada primero).
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DireccionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DireccionDto>>> GetAll()
    {
        return Ok(await _service.ObtenerDelUsuarioAsync(UsuarioId));
    }

    // Registra una dirección.
    [HttpPost]
    [ProducesResponseType(typeof(DireccionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DireccionDto>> Create([FromBody] DireccionSaveDto dto)
    {
        var creada = await _service.CrearAsync(UsuarioId, dto);
        return StatusCode(StatusCodes.Status201Created, creada);
    }

    // Edita una dirección o la marca como predeterminada.
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DireccionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DireccionDto>> Update(int id, [FromBody] DireccionSaveDto dto)
    {
        var actualizada = await _service.ActualizarAsync(id, UsuarioId, dto);
        if (actualizada is null)
            return NotFound(new { mensaje = $"No existe una dirección con id {id}." });
        return Ok(actualizada);
    }

    // Elimina una dirección.
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _service.EliminarAsync(id, UsuarioId))
            return NotFound(new { mensaje = $"No existe una dirección con id {id}." });
        return NoContent();
    }
}
