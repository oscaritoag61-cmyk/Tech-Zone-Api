using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TechZone.Api.Models;
using TechZone.Api.Services;

namespace TechZone.Api.Controllers;

// Base común de los controladores: lee el usuario del token y convierte un Resultado
// del servicio en la respuesta HTTP correcta ({ "mensaje": "..." } cuando hay error).
public abstract class ApiControllerBase : ControllerBase
{
    // Id del usuario autenticado (viene en el token JWT).
    protected int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    protected bool EsAdmin => User.IsInRole(nameof(Rol.Administrador));

    protected ActionResult<T> Responder<T>(Resultado<T> resultado, int codigoExito = StatusCodes.Status200OK)
    {
        if (!resultado.Exito)
            return StatusCode(resultado.CodigoError, new { mensaje = resultado.Mensaje });
        return StatusCode(codigoExito, resultado.Datos);
    }
}
