using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.DTOs;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // Registra un cliente y devuelve su token (queda con sesión iniciada).
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponseDto>> Registro([FromBody] RegistroDto dto)
    {
        return Responder(await _authService.RegistrarAsync(dto), StatusCodes.Status201Created);
    }

    // Inicia sesión con correo y contraseña; devuelve el JWT y los datos del usuario.
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto dto)
    {
        return Responder(await _authService.LoginAsync(dto));
    }

    // Consulta los datos del usuario autenticado.
    [HttpGet("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UsuarioDto>> Perfil()
    {
        var perfil = await _authService.ObtenerPerfilAsync(UsuarioId);
        if (perfil is null)
            return NotFound(new { mensaje = "Usuario no encontrado." });
        return Ok(perfil);
    }

    // Edita nombre, apellidos y teléfono del usuario autenticado.
    [HttpPut("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> ActualizarPerfil([FromBody] PerfilUpdateDto dto)
    {
        var perfil = await _authService.ActualizarPerfilAsync(UsuarioId, dto);
        if (perfil is null)
            return NotFound(new { mensaje = "Usuario no encontrado." });
        return Ok(perfil);
    }
}
