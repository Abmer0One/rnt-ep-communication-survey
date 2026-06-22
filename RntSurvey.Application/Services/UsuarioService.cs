using AutoMapper;
using RntSurvey.Application.DTOs.Usuario;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UsuarioService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
        return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
    }

    public async Task<IEnumerable<UsuarioDto>> GetAtivosAsync()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAtivosAsync();
        return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        return usuario == null ? null : _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<UsuarioDto?> GetByUsernameAsync(string username)
    {
        var usuario = await _unitOfWork.Usuarios.GetByUsernameAsync(username);
        return usuario == null ? null : _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<UsuarioDto> CreateAsync(UsuarioCreateDto dto)
    {
        if (await UsuarioExisteAsync(dto.Username))
            throw new Exception("Usuário já existe no sistema");

        var usuario = _mapper.Map<Usuario>(dto);
        await _unitOfWork.Usuarios.AddAsync(usuario);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UsuarioCreateDto dto)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null)
            throw new Exception("Usuário não encontrado");

        _mapper.Map(dto, usuario);
        usuario.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Usuarios.UpdateAsync(usuario);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task DeleteAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null)
            throw new Exception("Usuário não encontrado");

        usuario.Ativo = false;
        usuario.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Usuarios.UpdateAsync(usuario);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> UsuarioExisteAsync(string username)
    {
        return await _unitOfWork.Usuarios.GetByUsernameAsync(username) != null;
    }
}
