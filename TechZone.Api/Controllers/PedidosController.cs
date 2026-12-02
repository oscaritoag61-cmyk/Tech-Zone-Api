using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Authorize(Roles = "Cliente")]
[Route("api/pedidos")]
public class PedidosController : ApiControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    // Checkout: crea el pedido, descuenta stock y vacía el carrito.
    [HttpPost]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoDto>> Create([FromBody] CrearPedidoDto dto)
    {
        return Responder(await _service.CrearAsync(UsuarioId, dto), StatusCodes.Status201Created);
    }

    // Historial de pedidos del cliente.
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> GetAll()
    {
        return Ok(await _service.ObtenerDelUsuarioAsync(UsuarioId));
    }

    // Detalle de un pedido (el cliente solo ve los suyos).
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> GetById(int id)
    {
        var pedido = await _service.ObtenerPorIdAsync(id, UsuarioId);
        if (pedido is null)
            return NotFound(new { mensaje = $"No existe un pedido con id {id}." });
        return Ok(pedido);
    }

    // Cancela un pedido mientras esté "Pendiente" (devuelve el stock).
    [HttpPut("{id:int}/cancelar")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> Cancel(int id)
    {
        return Responder(await _service.CancelarAsync(id, UsuarioId));
    }
}
