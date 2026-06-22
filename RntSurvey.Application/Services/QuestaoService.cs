using AutoMapper;
using RntSurvey.Application.DTOs.Questao;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class QuestaoService : IQuestaoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public QuestaoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<QuestaoDto>> GetByInqueritoAsync(int inqueritoId)
    {
        var questoes = await _unitOfWork.Questoes.GetByInqueritoAsync(inqueritoId);
        return _mapper.Map<IEnumerable<QuestaoDto>>(questoes);
    }

    public async Task<QuestaoDto?> GetByIdAsync(int id)
    {
        var questao = await _unitOfWork.Questoes.GetWithOpcoesAsync(id);
        return questao == null ? null : _mapper.Map<QuestaoDto>(questao);
    }

    public async Task<QuestaoDto> CreateAsync(QuestaoCreateDto dto)
    {
        var questao = _mapper.Map<Questao>(dto);
        questao.Ordem = await _unitOfWork.Questoes.GetMaxOrdemAsync(dto.InqueritoId) + 1;

        // Adicionar opções de resposta se houver
        if (dto.OpcoesResposta != null && dto.OpcoesResposta.Any())
        {
            int ordem = 1;
            foreach (var opcaoDto in dto.OpcoesResposta)
            {
                var opcao = _mapper.Map<OpcaoResposta>(opcaoDto);
                opcao.Ordem = ordem++;
                questao.OpcoesResposta.Add(opcao);
            }
        }

        // Adicionar configuração do gráfico
        questao.ConfiguracaoGrafico = new ConfiguracaoGrafico
        {
            TipoGrafico = dto.TipoGrafico,
            CorPrimaria = dto.CorPrimaria,
            CorSecundaria = dto.CorSecundaria
        };

        await _unitOfWork.Questoes.AddAsync(questao);
        await _unitOfWork.SaveChangesAsync();
        
        return _mapper.Map<QuestaoDto>(questao);
    }

    public async Task<QuestaoDto> UpdateAsync(int id, QuestaoCreateDto dto)
    {
        // Carregar questão com todas as relações
        var questao = await _unitOfWork.Questoes.GetWithOpcoesAsync(id);
        if (questao == null)
            throw new Exception("Questão não encontrada");

        // Atualizar campos básicos
        questao.Texto = dto.Texto;
        questao.TipoPergunta = dto.TipoPergunta;
        questao.Obrigatoria = dto.Obrigatoria;
        questao.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Questoes.UpdateAsync(questao);

        // Remover opções antigas e adicionar as novas
        var opcoesAntigas = questao.OpcoesResposta.ToList();
        foreach (var opcao in opcoesAntigas)
        {
            await _unitOfWork.OpcoesResposta.DeleteAsync(opcao);
        }

        if (dto.OpcoesResposta != null && dto.OpcoesResposta.Any())
        {
            int ordem = 1;
            foreach (var opcaoDto in dto.OpcoesResposta)
            {
                var novaOpcao = _mapper.Map<OpcaoResposta>(opcaoDto);
                novaOpcao.QuestaoId = id;
                novaOpcao.Ordem = ordem++;
                await _unitOfWork.OpcoesResposta.AddAsync(novaOpcao);
            }
        }

        // Atualizar configuração do gráfico
        var configGrafico = await _unitOfWork.ConfiguracoesGrafico.GetByQuestaoAsync(id);
        if (configGrafico != null)
        {
            configGrafico.TipoGrafico = dto.TipoGrafico;
            configGrafico.CorPrimaria = dto.CorPrimaria;
            configGrafico.CorSecundaria = dto.CorSecundaria;
            configGrafico.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.ConfiguracoesGrafico.UpdateAsync(configGrafico);
        }
        else
        {
            configGrafico = new ConfiguracaoGrafico
            {
                QuestaoId = id,
                TipoGrafico = dto.TipoGrafico,
                CorPrimaria = dto.CorPrimaria,
                CorSecundaria = dto.CorSecundaria
            };
            await _unitOfWork.ConfiguracoesGrafico.AddAsync(configGrafico);
        }

        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<QuestaoDto>(questao);
    }

    public async Task DeleteAsync(int id)
    {
        // Carregar questão com todas as relações
        var questao = await _unitOfWork.Questoes.GetWithOpcoesAsync(id);
        if (questao == null)
            throw new Exception("Questão não encontrada");

        // Eliminar RespostasDetalhe relacionadas
        var respostasDetalhe = await _unitOfWork.RespostasDetalhe.FindAsync(r => r.QuestaoId == id);
        if (respostasDetalhe.Any())
            await _unitOfWork.RespostasDetalhe.DeleteRangeAsync(respostasDetalhe);

        // Eliminar opções de resposta
        foreach (var opcao in questao.OpcoesResposta.ToList())
            await _unitOfWork.OpcoesResposta.DeleteAsync(opcao);

        // Eliminar configuração do gráfico
        var config = await _unitOfWork.ConfiguracoesGrafico.GetByQuestaoAsync(id);
        if (config != null)
            await _unitOfWork.ConfiguracoesGrafico.DeleteAsync(config);

        await _unitOfWork.Questoes.DeleteAsync(questao);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReordenarAsync(int inqueritoId, int questaoId, int novaOrdem)
    {
        await _unitOfWork.Questoes.ReordenarAsync(inqueritoId, questaoId, novaOrdem);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<ConfiguracaoGraficoDto?> GetConfiguracaoGraficoAsync(int questaoId)
    {
        var config = await _unitOfWork.ConfiguracoesGrafico.GetByQuestaoAsync(questaoId);
        return config == null ? null : _mapper.Map<ConfiguracaoGraficoDto>(config);
    }

    public async Task<ConfiguracaoGraficoDto> ConfigurarGraficoAsync(int questaoId, ConfiguracaoGraficoDto dto)
    {
        var config = await _unitOfWork.ConfiguracoesGrafico.GetByQuestaoAsync(questaoId);
        
        if (config == null)
        {
            config = new ConfiguracaoGrafico
            {
                QuestaoId = questaoId,
                TipoGrafico = dto.TipoGrafico,
                CorPrimaria = dto.CorPrimaria,
                CorSecundaria = dto.CorSecundaria
            };
            await _unitOfWork.ConfiguracoesGrafico.AddAsync(config);
        }
        else
        {
            config.TipoGrafico = dto.TipoGrafico;
            config.CorPrimaria = dto.CorPrimaria;
            config.CorSecundaria = dto.CorSecundaria;
            config.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.ConfiguracoesGrafico.UpdateAsync(config);
        }

        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<ConfiguracaoGraficoDto>(config);
    }
}
