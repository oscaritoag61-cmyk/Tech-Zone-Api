using TechZone.Api.DTOs;

namespace TechZone.Api.Services;

public interface IAuthService
{
    Task<Resultado<LoginResponseDto>> RegistrarAsync(RegistroDto dto);
    Task<Resultado<LoginResponseDto>> LoginAsync(LoginDto dto);
    Task<UsuarioDto?> ObtenerPerfilAsync(int usuarioId);
    Task<UsuarioDto?> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto);
}
