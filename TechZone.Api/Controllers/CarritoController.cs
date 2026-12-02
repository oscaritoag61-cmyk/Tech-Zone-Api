using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Authorize(Roles = "Cliente")]
[Route("api/carrito")]
public class CarritoController : ApiControllerBase
{
    private readonly ICarritoService _service;

    public CarritoController(ICarritoService service)
    {
        _service = service;
    }

    // Carrito del usuario con subtotal, envío y total.
    [HttpGet]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CarritoDto>> Get()
    {
        return Ok(await _service.ObtenerAsync(UsuarioId));
    }

    // Agrega un producto (si ya estaba, suma la cantidad). No permite superar el stock.
    [HttpPost("items")]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CarritoDto>> AddItem([FromBody] AgregarItemDto dto)
    {
        return Responder(await _service.AgregarAsync(UsuarioId, dto));
    }

    // Cambia la cantidad de un renglón del carrito ({id} es el id del renglón).
    [HttpPut("items/{id:int}")]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarritoDto>> UpdateItem(int id, [FromBody] ActualizarItemDto dto)
    {
        return Responder(await _service.ActualizarAsync(UsuarioId, id, dto));
    }

    // Quita un renglón del carrito.
    [HttpDelete("items/{id:int}")]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarritoDto>> DeleteItem(int id)
    {
        return Responder(await _service.EliminarAsync(UsuarioId, id));
    }
}
