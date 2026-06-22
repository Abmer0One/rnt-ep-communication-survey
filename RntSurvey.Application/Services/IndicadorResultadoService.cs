using AutoMapper;
using Microsoft.Extensions.Logging;
using RntSurvey.Application.DTOs.Indicador;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Enums;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class IndicadorResultadoService : IIndicadorResultadoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<IndicadorResultadoService> _logger;

    public IndicadorResultadoService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<IndicadorResultadoService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<IndicadorResultadoDto>> GetResultadosPorInqueritoAsync(int inqueritoId)
    {
        _logger.LogInformation("=== GetResultadosPorInqueritoAsync - InqueritoId: {InqueritoId} ===", inqueritoId);
        
        var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
        if (inquerito == null)
        {
            _logger.LogWarning("Inquérito não encontrado");
            return new List<IndicadorResultadoDto>();
        }
        
        if (!inquerito.TemIndicadores)
        {
            _logger.LogWarning("Inquérito não tem indicadores. TemIndicadores: {TemIndicadores}", inquerito.TemIndicadores);
            return new List<IndicadorResultadoDto>();
        }

        var grupos = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        var gruposList = grupos.ToList();
        _logger.LogInformation("Grupos encontrados: {Count}", gruposList.Count);
        
        var resultados = new List<IndicadorResultadoDto>();

        foreach (var grupo in gruposList)
        {
            _logger.LogInformation("Processando grupo - IndicadorId: {IndicadorId}, Questoes no grupo: {Count}", 
                grupo.IndicadorId, grupo.Questoes?.Count ?? 0);
                
            var resultado = await CalcularResultadoIndicadorAsync(inqueritoId, grupo.IndicadorId, grupo);
            if (resultado != null)
            {
                _logger.LogInformation("Resultado calculado - Indicador: {Nome}, Questoes: {Qtd}, TotalRespostas: {Total}", 
                    resultado.IndicadorNome, resultado.Questoes.Count, resultado.TotalRespostas);
                resultados.Add(resultado);
            }
            else
            {
                _logger.LogWarning("Resultado nulo para indicador {IndicadorId}", grupo.IndicadorId);
            }
        }

        _logger.LogInformation("Total de resultados: {Count}", resultados.Count);
        return resultados;
    }

    public async Task<IndicadorResultadoDto?> GetResultadoIndicadorAsync(int inqueritoId, int indicadorId)
    {
        var grupos = await _unitOfWork.GruposQuestoes.GetByInqueritoAsync(inqueritoId);
        var grupo = grupos.FirstOrDefault(g => g.IndicadorId == indicadorId);

        if (grupo == null)
            return null;

        return await CalcularResultadoIndicadorAsync(inqueritoId, indicadorId, grupo);
    }

    private async Task<IndicadorResultadoDto?> CalcularResultadoIndicadorAsync(int inqueritoId, int indicadorId, Domain.Entities.GrupoQuestoes grupo)
    {
        _logger.LogInformation("CalcularResultadoIndicadorAsync - InqueritoId: {InqueritoId}, IndicadorId: {IndicadorId}", inqueritoId, indicadorId);
        
        var indicador = await _unitOfWork.Indicadores.GetByIdAsync(indicadorId);
        if (indicador == null)
        {
            _logger.LogWarning("Indicador não encontrado: {IndicadorId}", indicadorId);
            return null;
        }

        var questoes = grupo.Questoes?.ToList() ?? new List<Questao>();
        _logger.LogInformation("Questões no grupo: {Count}", questoes.Count);
        
        if (!questoes.Any())
        {
            _logger.LogWarning("Nenhuma questão encontrada no grupo");
            return null;
        }

        var resultado = new IndicadorResultadoDto
        {
            IndicadorId = indicadorId,
            IndicadorNome = indicador.Nome,
            Descricao = indicador.Descricao,
            FormulaCalculo = indicador.FormulaCalculo,
            TipoGrafico = (int)indicador.TipoGrafico,
            TipoGraficoNome = indicador.TipoGrafico.ToString(),
            CorPrimaria = indicador.CorPrimaria,
            CorSecundaria = indicador.CorSecundaria,
            ValorMaximo = 5 // Escala padrão 1-5
        };

        // Calcular dados para cada questão do indicador
        decimal somaMedias = 0;
        int totalRespostasIndicador = 0;
        int questoesComRespostas = 0;

        foreach (var questao in questoes)
        {
            _logger.LogInformation("Processando questão {QuestaoId}: {Texto}", questao.Id, questao.Texto);
            
            // Usar GetByQuestaoAsync que inclui as relações necessárias
            var respostas = await _unitOfWork.RespostasDetalhe.GetByQuestaoAsync(questao.Id);
            var respostasList = respostas.ToList();
            
            _logger.LogInformation("Respostas encontradas para questão {QuestaoId}: {Count}", questao.Id, respostasList.Count);

            if (!respostasList.Any())
                continue;

            questoesComRespostas++;
            
            var questaoResumo = new ResumoQuestaoIndicador
            {
                QuestaoId = questao.Id,
                QuestaoTexto = questao.Texto,
                TotalRespostas = respostasList.Count
            };

            // Calcular média se for escala numérica
            var respostasNumericas = respostasList
                .Where(r => r.ValorNumerico.HasValue)
                .Select(r => (decimal)r.ValorNumerico.Value)
                .ToList();

            _logger.LogInformation("Questão {Id}: Tipo={Tipo}, RespostasNumericas={Numericas}, ComOpcao={Opcoes}", 
                questao.Id, questao.TipoPergunta, respostasNumericas.Count, 
                respostasList.Count(r => r.OpcaoRespostaId.HasValue));

            // Se não há valores numéricos diretos, calcular baseado na ordem das opções
            if (!respostasNumericas.Any() && questao.TipoPergunta == TipoPergunta.EscalaAvaliacao)
            {
                // Para escala de avaliação, usar a ordem da opção como valor
                var respostasComOpcao = respostasList
                    .Where(r => r.OpcaoRespostaId.HasValue)
                    .Join(questao.OpcoesResposta,
                        r => r.OpcaoRespostaId,
                        o => o.Id,
                        (r, o) => (decimal)o.Ordem)
                    .ToList();

                if (respostasComOpcao.Any())
                {
                    respostasNumericas = respostasComOpcao;
                    _logger.LogInformation("Questão {Id}: Usando Ordem das Opcoes, Count={Count}", 
                        questao.Id, respostasNumericas.Count);
                }
            }

            // Fallback: Se ainda não tem valores numéricos, tentar usar a ordem das opções para qualquer tipo
            if (!respostasNumericas.Any() && questao.OpcoesResposta.Any())
            {
                var respostasComOpcao = respostasList
                    .Where(r => r.OpcaoRespostaId.HasValue)
                    .Join(questao.OpcoesResposta,
                        r => r.OpcaoRespostaId,
                        o => o.Id,
                        (r, o) => (decimal)o.Ordem)
                    .ToList();

                if (respostasComOpcao.Any())
                {
                    respostasNumericas = respostasComOpcao;
                    _logger.LogInformation("Questão {Id}: Fallback usando Ordem das Opcoes, Count={Count}", 
                        questao.Id, respostasNumericas.Count);
                }
            }

            if (respostasNumericas.Any())
            {
                questaoResumo.MediaRespostas = respostasNumericas.Average();
                somaMedias += questaoResumo.MediaRespostas;
                
                _logger.LogInformation("Questão {Id}: Media calculada = {Media}", 
                    questao.Id, questaoResumo.MediaRespostas);
            }
            else
            {
                _logger.LogWarning("Questão {Id}: Nao foi possível calcular media! Tipo={Tipo}", 
                    questao.Id, questao.TipoPergunta);
            }

            // Agrupar por opção
            var opcoesAgrupadas = respostasList
                .Where(r => r.OpcaoRespostaId.HasValue)
                .GroupBy(r => r.OpcaoRespostaId)
                .Select(g => new
                {
                    OpcaoId = g.Key,
                    Quantidade = g.Count(),
                    Opcao = questao.OpcoesResposta.FirstOrDefault(o => o.Id == g.Key)
                })
                .Where(x => x.Opcao != null)
                .ToList();

            foreach (var opcao in opcoesAgrupadas)
            {
                questaoResumo.Opcoes.Add(new ResumoOpcaoIndicador
                {
                    OpcaoTexto = opcao.Opcao!.Texto,
                    Quantidade = opcao.Quantidade,
                    Percentual = respostasList.Any() ? (decimal)opcao.Quantidade / respostasList.Count * 100 : 0
                });
            }

            resultado.Questoes.Add(questaoResumo);
            totalRespostasIndicador += respostasList.Count;
        }

        // Calcular valor geral do indicador (média das médias)
        if (resultado.Questoes.Any())
        {
            resultado.ValorCalculado = somaMedias / resultado.Questoes.Count;
            resultado.Percentual = (resultado.ValorCalculado / resultado.ValorMaximo) * 100;
            
            _logger.LogInformation("ValorCalculado: {Valor}, Percentual: {Pct}%, QuestoesComRespostas: {Qtd}", 
                resultado.ValorCalculado, resultado.Percentual, resultado.Questoes.Count);
        }
        else
        {
            _logger.LogWarning("Nenhuma questão com respostas encontrada!");
        }

        resultado.TotalRespostas = totalRespostasIndicador;

        // Preparar dados para o gráfico
        resultado.DadosGrafico = PrepararDadosGrafico(resultado, indicador.TipoGrafico);
        
        _logger.LogInformation("Resultado final - Questoes: {Qtd}, TotalRespostas: {Total}, DadosGrafico: {Dados}", 
            resultado.Questoes.Count, resultado.TotalRespostas, resultado.DadosGrafico.Count);

        return resultado;
    }

    private List<DadoGraficoIndicador> PrepararDadosGrafico(IndicadorResultadoDto resultado, TipoGrafico tipoGrafico)
    {
        _logger.LogInformation("PrepararDadosGrafico - TipoGrafico: {Tipo}, Questoes: {Count}", tipoGrafico, resultado.Questoes.Count);
        
        var dados = new List<DadoGraficoIndicador>();

        // Log para debug
        foreach (var q in resultado.Questoes)
        {
            _logger.LogInformation("Questão {Id}: {Texto}, Media: {Media}, TotalRespostas: {Total}, Opcoes: {Opcoes}", 
                q.QuestaoId, q.QuestaoTexto, q.MediaRespostas, q.TotalRespostas, q.Opcoes.Count);
        }

        switch (tipoGrafico)
        {
            case TipoGrafico.Pizza:
            case TipoGrafico.Doughnut:
                // Para gráficos pizza/doughnut: mostrar distribuição percentual das opções
                // Agrupar todas as opções de todas as questões
                var todasOpcoes = resultado.Questoes
                    .SelectMany(q => q.Opcoes)
                    .GroupBy(o => o.OpcaoTexto)
                    .Select(g => new
                    {
                        OpcaoTexto = g.Key,
                        Quantidade = g.Sum(o => o.Quantidade)
                    })
                    .OrderByDescending(o => o.Quantidade)
                    .ToList();

                var totalOpcoes = todasOpcoes.Sum(o => o.Quantidade);
                if (totalOpcoes > 0)
                {
                    foreach (var opcao in todasOpcoes)
                    {
                        var percentual = (decimal)opcao.Quantidade / totalOpcoes * 100;
                        
                        dados.Add(new DadoGraficoIndicador
                        {
                            Label = $"{opcao.OpcaoTexto} ({opcao.Quantidade})",
                            Valor = Math.Round(percentual, 2),
                            Cor = resultado.CorPrimaria
                        });
                    }
                }
                _logger.LogInformation("Pizza/Doughnut: {Count} dados gerados", dados.Count);
                break;

            case TipoGrafico.Barra:
            case TipoGrafico.Linha:
                // Para gráficos barra/linha: mostrar distribuição percentual das opções (igual Pizza/Doughnut)
                // Agrupar TODAS as opções de TODAS as questões do indicador
                var todasOpcoesBarra = resultado.Questoes
                    .SelectMany(q => q.Opcoes)
                    .GroupBy(o => o.OpcaoTexto)
                    .Select(g => new
                    {
                        OpcaoTexto = g.Key,
                        Quantidade = g.Sum(o => o.Quantidade)
                    })
                    .OrderByDescending(o => o.Quantidade)
                    .ToList();

                var totalOpcoesBarra = todasOpcoesBarra.Sum(o => o.Quantidade);
                if (totalOpcoesBarra > 0)
                {
                    foreach (var opcao in todasOpcoesBarra)
                    {
                        var percentual = (decimal)opcao.Quantidade / totalOpcoesBarra * 100;
                        
                        _logger.LogInformation("Opção: {Opcao}, Quantidade: {Qtd}, Percentual: {Pct}%", 
                            opcao.OpcaoTexto, opcao.Quantidade, Math.Round(percentual, 2));
                        
                        dados.Add(new DadoGraficoIndicador
                        {
                            Label = $"{opcao.OpcaoTexto} ({opcao.Quantidade})",
                            Valor = Math.Round(percentual, 2),
                            Cor = resultado.CorPrimaria
                        });
                    }
                }
                _logger.LogInformation("Barra/Linha: {Count} dados gerados, Total: {Total}", dados.Count, totalOpcoesBarra);
                break;

            case TipoGrafico.Radar:
                // Para radar: mostrar percentual de cada questão em relação ao valor máximo
                foreach (var questao in resultado.Questoes)
                {
                    var percentual = resultado.ValorMaximo > 0 
                        ? (questao.MediaRespostas / resultado.ValorMaximo.Value) * 100 
                        : 0;
                    
                    dados.Add(new DadoGraficoIndicador
                    {
                        Label = questao.QuestaoTexto.Length > 20 ? questao.QuestaoTexto[..20] + "..." : questao.QuestaoTexto,
                        Valor = Math.Round(percentual, 2),
                        Cor = resultado.CorPrimaria
                    });
                }
                break;

            default:
                // Padrão: percentual geral do indicador
                if (resultado.Percentual.HasValue)
                {
                    dados.Add(new DadoGraficoIndicador
                    {
                        Label = resultado.IndicadorNome,
                        Valor = Math.Round(resultado.Percentual.Value, 2),
                        Cor = resultado.CorPrimaria
                    });
                }
                break;
        }

        _logger.LogInformation("Total de dados para gráfico: {Count}", dados.Count);
        return dados;
    }

    public Task<byte[]> GerarPdfResultadosIndicadoresAsync(int inqueritoId)
    {
        // Implementação futura - gerar PDF com gráficos
        throw new NotImplementedException("Geração de PDF será implementada futuramente.");
    }
}
