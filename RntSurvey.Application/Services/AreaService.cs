using AutoMapper;
using RntSurvey.Application.DTOs.Area;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class AreaService : IAreaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AreaService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AreaDto>> GetAllAsync()
    {
        var areas = await _unitOfWork.Areas.GetAllAsync();
        return _mapper.Map<IEnumerable<AreaDto>>(areas);
    }

    public async Task<IEnumerable<AreaDto>> GetAtivasAsync()
    {
        var areas = await _unitOfWork.Areas.GetAtivasAsync();
        return _mapper.Map<IEnumerable<AreaDto>>(areas);
    }

    public async Task<AreaDto?> GetByIdAsync(int id)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(id);
        return area == null ? null : _mapper.Map<AreaDto>(area);
    }

    public async Task<AreaDto?> GetByCodigoAsync(string codigo)
    {
        var area = await _unitOfWork.Areas.GetByCodigoAsync(codigo);
        return area == null ? null : _mapper.Map<AreaDto>(area);
    }

    public async Task<AreaDto> CreateAsync(AreaCreateDto dto)
    {
        var area = _mapper.Map<Area>(dto);
        await _unitOfWork.Areas.AddAsync(area);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<AreaDto>(area);
    }

    public async Task<AreaDto> UpdateAsync(AreaUpdateDto dto)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(dto.Id);
        if (area == null)
            throw new Exception("Área não encontrada");

        _mapper.Map(dto, area);
        area.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Areas.UpdateAsync(area);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<AreaDto>(area);
    }

    public async Task DeleteAsync(int id)
    {
        var area = await _unitOfWork.Areas.GetByIdAsync(id);
        if (area == null)
            throw new Exception("Área não encontrada");

        await _unitOfWork.Areas.DeleteAsync(area);
        await _unitOfWork.SaveChangesAsync();
    }
}
