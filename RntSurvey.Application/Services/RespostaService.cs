using AutoMapper;
using RntSurvey.Application.DTOs.Resposta;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Enums;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class RespostaService : IRespostaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RespostaService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<int> SubmitAsync(RespostaSubmitDto dto, string? ipAddress = null)
    {
        // Tentar buscar pelo token público primeiro
        var inquerito = await _unitOfWork.Inqueritos.GetByTokenAsync(dto.TokenInquerito);
        
        // Se não encontrou, verificar se é um token com limite
        if (inquerito == null)
        {
            var tokenAcessoPublico = await _unitOfWork.TokensAcessoPublico.GetByTokenAsync(dto.TokenInquerito);
            if (tokenAcessoPublico != null)
            {
                // Buscar o inquérito pelo TokenPublico associado
                inquerito = await _unitOfWork.Inqueritos.GetByTokenAsync(tokenAcessoPublico.Inquerito.TokenPublico);
            }
        }
        
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var respostaInquerito = new RespostaInquerito
        {
            InqueritoId = inquerito.Id,
            IpAddress = ipAddress,
            DataResposta = DateTime.UtcNow
        };

        await _unitOfWork.RespostasInquerito.AddAsync(respostaInquerito);
        await _unitOfWork.SaveChangesAsync();

        foreach (var respostaDto in dto.Respostas)
        {
            var questao = await _unitOfWork.Questoes.GetByIdAsync(respostaDto.QuestaoId);
            if (questao == null) continue;

            var respostaDetalhe = new RespostaDetalhe
            {
                RespostaInqueritoId = respostaInquerito.Id,
                QuestaoId = respostaDto.QuestaoId,
                ValorTexto = respostaDto.ValorTexto,
                ValorNumerico = respostaDto.ValorNumerico
            };

            // Se for escolha única, guardar a opção selecionada
            if (questao.TipoPergunta == TipoPergunta.EscolhaUnica && respostaDto.OpcaoRespostaId.HasValue)
            {
                respostaDetalhe.OpcaoRespostaId = respostaDto.OpcaoRespostaId;
            }
            // Se for escolha múltipla, guardar a primeira opção (depois iterar pelas restantes)
            else if (questao.TipoPergunta == TipoPergunta.EscolhaMultipla && respostaDto.OpcoesSelecionadas?.Any() == true)
            {
                // Para escolha múltipla, criar um registro para cada opção selecionada
                foreach (var opcaoId in respostaDto.OpcoesSelecionadas)
                {
                    if (opcaoId == respostaDto.OpcoesSelecionadas.First())
                    {
                        respostaDetalhe.OpcaoRespostaId = opcaoId;
                    }
                    else
                    {
                        await _unitOfWork.RespostasDetalhe.AddAsync(new RespostaDetalhe
                        {
                            RespostaInqueritoId = respostaInquerito.Id,
                            QuestaoId = respostaDto.QuestaoId,
                            OpcaoRespostaId = opcaoId
                        });
                    }
                }
            }
            else if (questao.TipoPergunta == TipoPergunta.EscalaAvaliacao && respostaDto.OpcaoRespostaId.HasValue)
            {
                respostaDetalhe.OpcaoRespostaId = respostaDto.OpcaoRespostaId;
                respostaDetalhe.ValorNumerico = respostaDto.ValorNumerico;
            }

            await _unitOfWork.RespostasDetalhe.AddAsync(respostaDetalhe);
        }

        await _unitOfWork.SaveChangesAsync();
        return respostaInquerito.Id;
    }

    public async Task<IEnumerable<RespostaInqueritoDto>> GetByInqueritoAsync(int inqueritoId)
    {
        var respostas = await _unitOfWork.RespostasInquerito.GetByInqueritoAsync(inqueritoId);
        return _mapper.Map<IEnumerable<RespostaInqueritoDto>>(respostas);
    }

    public async Task<RespostaInqueritoDto?> GetByIdAsync(int id)
    {
        var resposta = await _unitOfWork.RespostasInquerito.GetWithDetalhesAsync(id);
        return resposta == null ? null : _mapper.Map<RespostaInqueritoDto>(resposta);
    }

    public async Task<IEnumerable<ResultadoQuestaoDto>> GetResultadosByInqueritoAsync(int inqueritoId)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var resultados = new List<ResultadoQuestaoDto>();

        foreach (var questao in inquerito.Questoes)
        {
            var respostasDetalhe = await _unitOfWork.RespostasDetalhe.GetByQuestaoAsync(questao.Id);
            var respostasList = respostasDetalhe.ToList();

            // Obter configuração do gráfico
            var configGrafico = await _unitOfWork.ConfiguracoesGrafico.GetByQuestaoAsync(questao.Id);

            var resultado = new ResultadoQuestaoDto
            {
                QuestaoId = questao.Id,
                QuestaoTexto = questao.Texto,
                TipoPergunta = questao.TipoPergunta.ToString(),
                TotalRespostas = respostasList.Count,
                TipoGrafico = configGrafico?.TipoGrafico != null ? (int)configGrafico.TipoGrafico : 1,
                CorPrimaria = configGrafico?.CorPrimaria ?? "#007bff",
                CorSecundaria = configGrafico?.CorSecundaria ?? "#6c757d"
            };

            if (questao.TipoPergunta == TipoPergunta.EscolhaUnica || questao.TipoPergunta == TipoPergunta.EscolhaMultipla || questao.TipoPergunta == TipoPergunta.EscalaAvaliacao)
            {
                var resumoOpcoes = new List<ResumoOpcaoDto>();
                foreach (var opcao in questao.OpcoesResposta)
                {
                    var quantidade = respostasList.Count(r => r.OpcaoRespostaId == opcao.Id);
                    var percentagem = respostasList.Any() ? (double)quantidade / respostasList.Count * 100 : 0;

                    resumoOpcoes.Add(new ResumoOpcaoDto
                    {
                        OpcaoId = opcao.Id,
                        OpcaoTexto = opcao.Texto,
                        Quantidade = quantidade,
                        Percentagem = Math.Round(percentagem, 2)
                    });
                }
                resultado.ResumoOpcoes = resumoOpcoes;
            }
            else if (questao.TipoPergunta == TipoPergunta.TextoLivre)
            {
                resultado.RespostasTexto = respostasList
                    .Where(r => !string.IsNullOrEmpty(r.ValorTexto))
                    .Select(r => new RespostaTextoDto
                    {
                        Texto = r.ValorTexto!,
                        DataResposta = r.RespostaInquerito.DataResposta
                    })
                    .ToList();
            }

            resultados.Add(resultado);
        }

        return resultados;
    }

    public async Task<int> CountByInqueritoAsync(int inqueritoId)
    {
        return await _unitOfWork.RespostasInquerito.CountByInqueritoAsync(inqueritoId);
    }
}
