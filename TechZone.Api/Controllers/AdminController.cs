using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Authorize(Roles = "Administrador")]
[Route("api/admin")]
public class AdminController : ApiControllerBase
{
    private readonly IPedidoService _service;

    public AdminController(IPedidoService service)
    {
        _service = service;
    }

    // Todos los pedidos, opcionalmente filtrados por estado (?estado=Pendiente).
    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> GetPedidos([FromQuery] string? estado)
    {
        EstadoPedido? filtro = null;
        if (!string.IsNullOrWhiteSpace(estado))
        {
            if (!Enum.TryParse<EstadoPedido>(estado, true, out var valor))
                return BadRequest(new { mensaje = "Estado inválido. Usa Pendiente, Pagado, Enviado, Entregado o Cancelado." });
            filtro = valor;
        }
        return Ok(await _service.ObtenerTodosAsync(filtro));
    }

    // Cambia el estado: Pendiente → Pagado → Enviado → Entregado, o Cancelado (solo antes del envío).
    [HttpPut("pedidos/{id:int}/estado")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> CambiarEstado(int id, [FromBody] CambiarEstadoDto dto)
    {
        return Responder(await _service.CambiarEstadoAsync(id, dto.Estado!.Value));
    }

    // Resumen: total de pedidos, ventas totales y productos con stock bajo (5 o menos).
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumenDto>> Resumen()
    {
        return Ok(await _service.ObtenerResumenAsync());
    }
}
