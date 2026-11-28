using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _repository;

    public DireccionService(IDireccionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DireccionDto>> ObtenerDelUsuarioAsync(int usuarioId) =>
        (await _repository.GetByUsuarioAsync(usuarioId)).Select(DireccionDto.DesdeModelo);

    public async Task<DireccionDto> CrearAsync(int usuarioId, DireccionSaveDto dto)
    {
        var direccion = new Direccion { UsuarioId = usuarioId };
        Copiar(dto, direccion);

        // Regla: la primera dirección siempre es la predeterminada.
        if (!(await _repository.GetByUsuarioAsync(usuarioId)).Any())
            direccion.Predeterminada = true;

        // Regla: solo puede haber una predeterminada.
        if (direccion.Predeterminada)
            await _repository.QuitarPredeterminadaAsync(usuarioId);

        await _repository.AddAsync(direccion);
        return DireccionDto.DesdeModelo(direccion);
    }

    public async Task<DireccionDto?> ActualizarAsync(int id, int usuarioId, DireccionSaveDto dto)
    {
        var direccion = await _repository.GetByIdAsync(id, usuarioId);
        if (direccion is null) return null;

        var eraPredeterminada = direccion.Predeterminada;
        Copiar(dto, direccion);

        if (direccion.Predeterminada && !eraPredeterminada)
            await _repository.QuitarPredeterminadaAsync(usuarioId, id);
        if (eraPredeterminada)
            direccion.Predeterminada = true; // siempre debe quedar una predeterminada

        await _repository.UpdateAsync(direccion);
        return DireccionDto.DesdeModelo(direccion);
    }

    // Si la dirección ya se usó en un pedido solo se oculta (Activa = false) para que el pedido
    // conserve su dirección; si no, se borra. Si era la predeterminada, otra toma su lugar.
    public async Task<bool> EliminarAsync(int id, int usuarioId)
    {
        var direccion = await _repository.GetByIdAsync(id, usuarioId);
        if (direccion is null) return false;

        var eraPredeterminada = direccion.Predeterminada;
        if (await _repository.UsadaEnPedidosAsync(id))
        {
            direccion.Activa = false;
            direccion.Predeterminada = false;
            await _repository.UpdateAsync(direccion);
        }
        else
        {
            await _repository.DeleteAsync(direccion);
        }

        if (eraPredeterminada)
        {
            var siguiente = (await _repository.GetByUsuarioAsync(usuarioId)).FirstOrDefault();
            if (siguiente is not null)
            {
                var entidad = await _repository.GetByIdAsync(siguiente.Id, usuarioId);
                entidad!.Predeterminada = true;
                await _repository.UpdateAsync(entidad);
            }
        }
        return true;
    }

    private static void Copiar(DireccionSaveDto dto, Direccion d)
    {
        d.Calle = dto.Calle.Trim();
        d.NumeroExterior = dto.NumeroExterior.Trim();
        d.NumeroInterior = string.IsNullOrWhiteSpace(dto.NumeroInterior) ? null : dto.NumeroInterior.Trim();
        d.Colonia = dto.Colonia.Trim();
        d.Ciudad = dto.Ciudad.Trim();
        d.Estado = dto.Estado.Trim();
        d.CodigoPostal = dto.CodigoPostal.Trim();
        d.Referencias = string.IsNullOrWhiteSpace(dto.Referencias) ? null : dto.Referencias.Trim();
        d.Predeterminada = dto.Predeterminada;
    }
}
