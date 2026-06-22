using AutoMapper;
using RntSurvey.Application.DTOs.GrupoQuestoes;
using RntSurvey.Application.DTOs.Inquerito;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class InqueritoService : IInqueritoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TokenAcessoPublicoService _tokenService;

    public InqueritoService(IUnitOfWork unitOfWork, IMapper mapper, TokenAcessoPublicoService tokenService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenService = tokenService;
    }

    public async Task<IEnumerable<InqueritoDto>> GetAllAsync()
    {
        var inqueritos = await _unitOfWork.Inqueritos.GetAllAsync();
        return _mapper.Map<IEnumerable<InqueritoDto>>(inqueritos);
    }

    public async Task<IEnumerable<InqueritoDto>> GetByAreaAsync(int areaId)
    {
        var inqueritos = await _unitOfWork.Inqueritos.GetByAreaAsync(areaId);
        return _mapper.Map<IEnumerable<InqueritoDto>>(inqueritos);
    }

    public async Task<IEnumerable<InqueritoDto>> GetAtivosAsync()
    {
        var inqueritos = await _unitOfWork.Inqueritos.GetAtivosAsync();
        return _mapper.Map<IEnumerable<InqueritoDto>>(inqueritos);
    }

    public async Task<InqueritoDto?> GetByIdAsync(int id)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(id);
        return inquerito == null ? null : _mapper.Map<InqueritoDto>(inquerito);
    }

    public async Task<InqueritoDetailDto?> GetByIdWithDetailsAsync(int id, int? usuarioId = null)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(id);
        if (inquerito == null) return null;

        // Ordenar coleções em memória após carregar do banco
        foreach (var questao in inquerito.Questoes)
        {
            questao.OpcoesResposta = questao.OpcoesResposta.OrderBy(o => o.Ordem).ToList();
        }

        foreach (var grupo in inquerito.GruposIndicadores)
        {
            grupo.Questoes = grupo.Questoes.OrderBy(q => q.Ordem).ToList();
            foreach (var questao in grupo.Questoes)
            {
                questao.OpcoesResposta = questao.OpcoesResposta.OrderBy(o => o.Ordem).ToList();
            }
        }

        var dto = _mapper.Map<InqueritoDetailDto>(inquerito);
        
        // Buscar o total de respostas separadamente para evitar timeout
        dto.TotalRespostas = await _unitOfWork.RespostasInquerito.CountByInqueritoAsync(id);
        
        // Verificar se já existe alguma resposta (link público só disponível antes da primeira submissão)
        dto.UsuarioJaRespondeu = dto.TotalRespostas > 0;
        
        // Carregar tokens de acesso público
        dto.TokensAcessoPublico = (await _tokenService.GetByInqueritoAsync(id)).ToList();
        
        return dto;
    }

    public async Task<InqueritoDetailDto?> GetByTokenAsync(string token)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByTokenAsync(token);
        if (inquerito == null) return null;

        // Ordenar coleções em memória após carregar do banco
        foreach (var questao in inquerito.Questoes)
        {
            questao.OpcoesResposta = questao.OpcoesResposta.OrderBy(o => o.Ordem).ToList();
        }

        foreach (var grupo in inquerito.GruposIndicadores)
        {
            grupo.Questoes = grupo.Questoes.OrderBy(q => q.Ordem).ToList();
            foreach (var questao in grupo.Questoes)
            {
                questao.OpcoesResposta = questao.OpcoesResposta.OrderBy(o => o.Ordem).ToList();
            }
        }

        var dto = _mapper.Map<InqueritoDetailDto>(inquerito);
        
        // Buscar o total de respostas separadamente para evitar timeout
        dto.TotalRespostas = await _unitOfWork.RespostasInquerito.CountByInqueritoAsync(inquerito.Id);
        
        return dto;
    }

    public async Task<InqueritoDto> CreateAsync(InqueritoCreateDto dto, int userId)
    {
        var inquerito = _mapper.Map<Inquerito>(dto);
        inquerito.CreatedBy = userId;
        inquerito.TokenPublico = Guid.NewGuid().ToString("N");

        await _unitOfWork.Inqueritos.AddAsync(inquerito);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<InqueritoDto>(inquerito);
    }

    public async Task<InqueritoDto> UpdateAsync(int id, InqueritoUpdateDto dto)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(id);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        _mapper.Map(dto, inquerito);
        inquerito.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Inqueritos.UpdateAsync(inquerito);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<InqueritoDto>(inquerito);
    }

    public async Task DeleteAsync(int id)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(id);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        await _unitOfWork.Inqueritos.DeleteAsync(inquerito);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> TokenExisteAsync(string token)
    {
        return await _unitOfWork.Inqueritos.TokenExisteAsync(token);
    }

    public async Task<bool> IsAtivoAsync(int id)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(id);
        if (inquerito == null) return false;

        return inquerito.Ativo && 
               inquerito.DataInicio <= DateTime.UtcNow && 
               inquerito.DataFim >= DateTime.UtcNow;
    }

    // Métodos para indicadores
    public async Task<IEnumerable<GrupoQuestoesDto>> GetGruposIndicadoresAsync(int inqueritoId)
    {
        var grupos = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        return _mapper.Map<IEnumerable<GrupoQuestoesDto>>(grupos);
    }

    public async Task<GrupoQuestoesDto> AdicionarIndicadorAsync(int inqueritoId, int indicadorId)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var indicador = await _unitOfWork.Indicadores.GetByIdAsync(indicadorId);
        if (indicador == null)
            throw new Exception("Indicador não encontrado");

        // Verificar se já existe
        var gruposExistentes = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        if (gruposExistentes.Any(g => g.IndicadorId == indicadorId))
            throw new Exception("Este indicador já está associado ao inquérito");

        var maxOrdem = await _unitOfWork.GruposQuestoes.GetMaxOrdemAsync(inqueritoId);

        var grupo = new GrupoQuestoes
        {
            InqueritoId = inqueritoId,
            IndicadorId = indicadorId,
            Ordem = maxOrdem + 1
        };

        await _unitOfWork.GruposQuestoes.AddAsync(grupo);
        await _unitOfWork.SaveChangesAsync();

        // Atualizar flag TemIndicadores
        if (!inquerito.TemIndicadores)
        {
            inquerito.TemIndicadores = true;
            await _unitOfWork.Inqueritos.UpdateAsync(inquerito);
            await _unitOfWork.SaveChangesAsync();
        }

        return _mapper.Map<GrupoQuestoesDto>(grupo);
    }

    public async Task RemoverIndicadorAsync(int grupoId)
    {
        var grupo = await _unitOfWork.GruposQuestoes.GetWithQuestoesAsync(grupoId);
        if (grupo == null)
            throw new Exception("Grupo não encontrado");

        // Verificar se tem questões
        if (grupo.Questoes.Any())
            throw new Exception("Não é possível remover um indicador que tem questões associadas. Remova as questões primeiro.");

        var inqueritoId = grupo.InqueritoId;
        await _unitOfWork.GruposQuestoes.DeleteAsync(grupo);
        await _unitOfWork.SaveChangesAsync();

        // Verificar se ainda há grupos
        var gruposRestantes = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        if (!gruposRestantes.Any())
        {
            var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
            if (inquerito != null)
            {
                inquerito.TemIndicadores = false;
                await _unitOfWork.Inqueritos.UpdateAsync(inquerito);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }

    public async Task ReordenarIndicadoresAsync(int inqueritoId, List<int> novaOrdem)
    {
        var grupos = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        var gruposList = grupos.ToList();

        for (int i = 0; i < novaOrdem.Count; i++)
        {
            var grupo = gruposList.FirstOrDefault(g => g.Id == novaOrdem[i]);
            if (grupo != null)
            {
                grupo.Ordem = i + 1;
                await _unitOfWork.GruposQuestoes.UpdateAsync(grupo);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AtivarIndicadoresAsync(int inqueritoId, bool ativar)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        inquerito.TemIndicadores = ativar;
        await _unitOfWork.Inqueritos.UpdateAsync(inquerito);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReordenarQuestoesAsync(int inqueritoId, List<int> novaOrdem)
    {
        var questoes = await _unitOfWork.Questoes.GetByInqueritoAsync(inqueritoId);
        var questoesList = questoes.ToList();

        for (int i = 0; i < novaOrdem.Count; i++)
        {
            var questao = questoesList.FirstOrDefault(q => q.Id == novaOrdem[i]);
            if (questao != null)
            {
                // Se é questão independente (sem indicador), atualizar OrdemGlobal
                // Usar valores que permitam ordenação mista com indicadores (1, 2, 3...)
                if (questao.GrupoQuestoesId == null)
                {
                    questao.OrdemGlobal = i + 1;
                }
                // Sempre atualizar Ordem para manter consistência
                questao.Ordem = i + 1;
                await _unitOfWork.Questoes.UpdateAsync(questao);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReordenarIndicadoresComPosicoesAsync(int inqueritoId, Dictionary<int, int> posicoes)
    {
        var grupos = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        var gruposList = grupos.ToList();

        foreach (var grupo in gruposList)
        {
            if (posicoes.TryGetValue(grupo.Id, out int ordem))
            {
                grupo.Ordem = ordem;
                await _unitOfWork.GruposQuestoes.UpdateAsync(grupo);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReordenarQuestoesComPosicoesAsync(int inqueritoId, Dictionary<int, int> posicoes)
    {
        var questoes = await _unitOfWork.Questoes.GetByInqueritoAsync(inqueritoId);
        var questoesList = questoes.ToList();

        foreach (var questao in questoesList)
        {
            if (posicoes.TryGetValue(questao.Id, out int ordem))
            {
                // Se é questão independente (sem indicador), atualizar OrdemGlobal
                if (questao.GrupoQuestoesId == null)
                {
                    questao.OrdemGlobal = ordem;
                }
                // Sempre atualizar Ordem para manter consistência
                questao.Ordem = ordem;
                await _unitOfWork.Questoes.UpdateAsync(questao);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
