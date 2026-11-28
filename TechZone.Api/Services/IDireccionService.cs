using TechZone.Api.DTOs;

namespace TechZone.Api.Services;

public interface IDireccionService
{
    Task<IEnumerable<DireccionDto>> ObtenerDelUsuarioAsync(int usuarioId);
    Task<DireccionDto> CrearAsync(int usuarioId, DireccionSaveDto dto);
    Task<DireccionDto?> ActualizarAsync(int id, int usuarioId, DireccionSaveDto dto);
    Task<bool> EliminarAsync(int id, int usuarioId);
}
