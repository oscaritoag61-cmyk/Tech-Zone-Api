using TechZone.Api.DTOs;

namespace TechZone.Api.Services;

public interface ICarritoService
{
    Task<CarritoDto> ObtenerAsync(int usuarioId);
    Task<Resultado<CarritoDto>> AgregarAsync(int usuarioId, AgregarItemDto dto);
    Task<Resultado<CarritoDto>> ActualizarAsync(int usuarioId, int itemId, ActualizarItemDto dto);
    Task<Resultado<CarritoDto>> EliminarAsync(int usuarioId, int itemId);
}
