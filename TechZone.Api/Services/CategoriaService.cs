using TechZone.Api.DTOs;
using TechZone.Api.Models;
using TechZone.Api.Repositories;

namespace TechZone.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoriaDto>> ObtenerTodasAsync(bool incluirInactivas) =>
        (await _repository.GetAllAsync(incluirInactivas)).Select(CategoriaDto.DesdeModelo);

    public async Task<Resultado<CategoriaDto>> CrearAsync(CategoriaSaveDto dto)
    {
        if (await _repository.ExisteNombreAsync(dto.Nombre.Trim()))
            return Resultado<CategoriaDto>.Conflicto("Ya existe una categoría con ese nombre.");

        var categoria = await _repository.AddAsync(new Categoria
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Activa = dto.Activa
        });
        return Resultado<CategoriaDto>.Ok(CategoriaDto.DesdeModelo(categoria));
    }

    public async Task<Resultado<CategoriaDto>> ActualizarAsync(int id, CategoriaSaveDto dto)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria is null)
            return Resultado<CategoriaDto>.NoEncontrado($"No existe una categoría con id {id}.");

        if (await _repository.ExisteNombreAsync(dto.Nombre.Trim(), id))
            return Resultado<CategoriaDto>.Conflicto("Ya existe una categoría con ese nombre.");

        categoria.Nombre = dto.Nombre.Trim();
        categoria.Descripcion = dto.Descripcion.Trim();
        categoria.Activa = dto.Activa;
        await _repository.UpdateAsync(categoria);
        return Resultado<CategoriaDto>.Ok(CategoriaDto.DesdeModelo(categoria));
    }

    // Borrado lógico: la categoría y sus productos dejan de verse en la tienda.
    public async Task<bool> DesactivarAsync(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria is null) return false;

        categoria.Activa = false;
        await _repository.UpdateAsync(categoria);
        return true;
    }
}
