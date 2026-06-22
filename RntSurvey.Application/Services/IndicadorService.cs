using AutoMapper;
using RntSurvey.Application.DTOs.Indicador;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class IndicadorService : IIndicadorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public IndicadorService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<IndicadorDto>> GetAllAsync()
    {
        var indicadores = await _unitOfWork.Indicadores.GetAllAsync();
        return _mapper.Map<IEnumerable<IndicadorDto>>(indicadores);
    }

    public async Task<IEnumerable<IndicadorDto>> GetAtivosAsync()
    {
        var indicadores = await _unitOfWork.Indicadores.GetAtivosAsync();
        return _mapper.Map<IEnumerable<IndicadorDto>>(indicadores);
    }

    public async Task<IndicadorDto?> GetByIdAsync(int id)
    {
        var indicador = await _unitOfWork.Indicadores.GetWithGruposAsync(id);
        return indicador == null ? null : _mapper.Map<IndicadorDto>(indicador);
    }

    public async Task<IndicadorDto> CreateAsync(IndicadorCreateDto dto)
    {
        var indicador = _mapper.Map<Indicador>(dto);
        indicador.Ativo = true;

        await _unitOfWork.Indicadores.AddAsync(indicador);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<IndicadorDto>(indicador);
    }

    public async Task<IndicadorDto> UpdateAsync(int id, IndicadorUpdateDto dto)
    {
        var indicador = await _unitOfWork.Indicadores.GetByIdAsync(id);
        if (indicador == null)
            throw new Exception("Indicador não encontrado");

        _mapper.Map(dto, indicador);
        indicador.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Indicadores.UpdateAsync(indicador);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<IndicadorDto>(indicador);
    }

    public async Task DeleteAsync(int id)
    {
        var indicador = await _unitOfWork.Indicadores.GetWithGruposAsync(id);
        if (indicador == null)
            throw new Exception("Indicador não encontrado");

        if (indicador.Grupos.Any())
            throw new Exception("Não é possível eliminar um indicador que está em uso em inquéritos.");

        await _unitOfWork.Indicadores.DeleteAsync(indicador);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AtivarDesativarAsync(int id)
    {
        var indicador = await _unitOfWork.Indicadores.GetByIdAsync(id);
        if (indicador == null)
            throw new Exception("Indicador não encontrado");

        indicador.Ativo = !indicador.Ativo;
        indicador.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Indicadores.UpdateAsync(indicador);
        await _unitOfWork.SaveChangesAsync();
    }
}
