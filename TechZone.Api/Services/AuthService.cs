using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TechZone.Api.Auth;
using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly JwtSettings _jwt;

    public AuthService(IUsuarioRepository usuarios, IOptions<JwtSettings> jwt)
    {
        _usuarios = usuarios;
        _jwt = jwt.Value;
    }

    public async Task<Resultado<LoginResponseDto>> RegistrarAsync(RegistroDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        if (await _usuarios.ExisteEmailAsync(email))
            return Resultado<LoginResponseDto>.Conflicto("Ya existe una cuenta con ese correo.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Email = email,
            Telefono = dto.Telefono.Trim(),
            Rol = Rol.Cliente, // Regla de negocio: el registro público siempre crea clientes.
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Carrito = new Carrito()
        };
        await _usuarios.AddAsync(usuario);
        return Resultado<LoginResponseDto>.Ok(GenerarToken(usuario));
    }

    public async Task<Resultado<LoginResponseDto>> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarios.GetByEmailAsync(dto.Email.Trim().ToLower());

        // Mismo mensaje si falla el correo o la contraseña: no revela qué correos existen.
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            return Resultado<LoginResponseDto>.NoAutorizado("Correo o contraseña incorrectos.");

        if (!usuario.Activo)
            return Resultado<LoginResponseDto>.Prohibido("Tu cuenta está desactivada.");

        return Resultado<LoginResponseDto>.Ok(GenerarToken(usuario));
    }

    public async Task<UsuarioDto?> ObtenerPerfilAsync(int usuarioId)
    {
        var usuario = await _usuarios.GetByIdAsync(usuarioId);
        return usuario is null ? null : UsuarioDto.DesdeModelo(usuario);
    }

    public async Task<UsuarioDto?> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto)
    {
        var usuario = await _usuarios.GetByIdAsync(usuarioId);
        if (usuario is null) return null;

        usuario.Nombre = dto.Nombre.Trim();
        usuario.Apellidos = dto.Apellidos.Trim();
        usuario.Telefono = dto.Telefono.Trim();
        await _usuarios.UpdateAsync(usuario);
        return UsuarioDto.DesdeModelo(usuario);
    }

    private LoginResponseDto GenerarToken(Usuario usuario)
    {
        var expiracion = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()) // "Cliente" o "Administrador"
        };

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expiracion,
            signingCredentials: credenciales);

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Usuario = UsuarioDto.DesdeModelo(usuario)
        };
    }
}
