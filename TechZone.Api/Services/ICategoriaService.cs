using TechZone.Api.DTOs;

namespace TechZone.Api.Services;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaDto>> ObtenerTodasAsync(bool incluirInactivas);
    Task<Resultado<CategoriaDto>> CrearAsync(CategoriaSaveDto dto);
    Task<Resultado<CategoriaDto>> ActualizarAsync(int id, CategoriaSaveDto dto);
    Task<bool> DesactivarAsync(int id);
}
