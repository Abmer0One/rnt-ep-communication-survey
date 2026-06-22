using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RntSurvey.Application.DTOs;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Entities;
using RntSurvey.Domain.Interfaces;

namespace RntSurvey.Application.Services;

public class FichaFisicaService : IFichaFisicaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FichaFisicaService> _logger;

    public FichaFisicaService(IUnitOfWork unitOfWork, ILogger<FichaFisicaService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    // Lock estático para evitar geração concorrente
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public async Task<int> CountByInqueritoAsync(int inqueritoId)
    {
        return await _unitOfWork.FichasFisicas.CountAsync(f => f.InqueritoId == inqueritoId);
    }

    public async Task<List<string>> GerarFichasAsync(int inqueritoId, int quantidade, bool apagarExistentes = false)
    {
        await _semaphore.WaitAsync();
        try
        {
            _logger.LogInformation("=== INÍCIO GerarFichasAsync === InqueritoId: {InqueritoId}, Quantidade: {Quantidade}, ApagarExistentes: {Apagar}", inqueritoId, quantidade, apagarExistentes);
            
            // Carregar inquerito com área (sem questões para ser mais rápido)
            var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
            if (inquerito == null)
                throw new Exception("Inquérito não encontrado");

            // Carregar área separadamente
            var area = await _unitOfWork.Areas.GetByIdAsync(inquerito.AreaId);
            if (area == null)
                throw new Exception("Área não encontrada");

            // Se deve apagar fichas existentes, fazer isso primeiro
            if (apagarExistentes)
            {
                var fichasParaApagar = await _unitOfWork.FichasFisicas.GetByInqueritoAsync(inqueritoId);
                var fichasList = fichasParaApagar.ToList();
                
                if (fichasList.Any())
                {
                    await _unitOfWork.FichasFisicas.DeleteRangeAsync(fichasList);
                    await _unitOfWork.SaveChangesAsync();
                    _logger.LogInformation("Apagadas {Count} fichas existentes do inquérito {InqueritoId}", fichasList.Count, inqueritoId);
                }
            }

            var fichas = new List<FichaFisica>();
            var codigosGerados = new List<string>();

            // Obter o número sequencial inicial (contar fichas existentes uma única vez)
            var fichasExistentes = await ContarFichasExistentesAsync(inqueritoId);
            var sequencialInicial = fichasExistentes + 1;
            
            _logger.LogInformation("Fichas existentes: {Existentes}, Sequencial inicial: {Inicial}, Quantidade a gerar: {Qtd}", fichasExistentes, sequencialInicial, quantidade);

            for (int i = 0; i < quantidade; i++)
            {
                // Código: CODIGOAREA-ANO-SEQ (ex: DTEC-2026-0001)
                var seq = sequencialInicial + i;
                var codigo = $"{area.Codigo}-{DateTime.Now.Year}-{seq:D4}";

                var ficha = new FichaFisica
                {
                    InqueritoId = inqueritoId,
                    AreaId = inquerito.AreaId,
                    CodigoUnico = codigo,
                    DataGeracao = DateTime.UtcNow
                };

                fichas.Add(ficha);
                codigosGerados.Add(codigo);
            }

            _logger.LogInformation("Lista de fichas criada com {Count} itens. Primeiro código: {Primeiro}, Último código: {Ultimo}", 
                fichas.Count, codigosGerados.First(), codigosGerados.Last());

            // Adicionar todas de uma vez
            await _unitOfWork.FichasFisicas.AddRangeAsync(fichas);
            
            _logger.LogInformation("Fichas adicionadas ao contexto. A salvar...");
            var registrosAfetados = await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("=== FIM GerarFichasAsync === Registros afetados: {Registros}, Códigos retornados: {Count}", registrosAfetados, codigosGerados.Count);
            
            return codigosGerados;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<byte[]> GerarPdfAsync(int inqueritoId, List<string> codigos)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var fichas = new List<FichaFisica>();
        foreach (var codigo in codigos)
        {
            var ficha = await _unitOfWork.FichasFisicas.GetByCodigoUnicoAsync(codigo);
            if (ficha != null)
                fichas.Add(ficha);
        }

        return GerarDocumentoPdf(inquerito, fichas);
    }

    public async Task<byte[]> GerarPdfTodasAsync(int inqueritoId)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var fichas = (await _unitOfWork.FichasFisicas.GetByInqueritoAsync(inqueritoId)).ToList();
        return GerarDocumentoPdf(inquerito, fichas);
    }

    // ── PDF ────────────────────────────────────────────────────────────────────
    private byte[] GerarDocumentoPdf(Inquerito inquerito, List<FichaFisica> fichas)
    {
        // Verificar se o inquérito tem indicadores
        bool temIndicadores = inquerito.TemIndicadores && inquerito.GruposIndicadores?.Any() == true;

        return Document.Create(container =>
        {
            foreach (var ficha in fichas)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header().Element(c => CabecalhoPdf(c, inquerito, ficha));
                    
                    if (temIndicadores)
                    {
                        page.Content().Element(c => CorpoPdfComIndicadores(c, inquerito));
                    }
                    else
                    {
                        var questoes = inquerito.Questoes.OrderBy(q => q.Ordem).ToList();
                        page.Content().Element(c => CorpoPdf(c, questoes));
                    }
                    
                    page.Footer().Element(c => RodapePdf(c, ficha));
                });
            }
        }).GeneratePdf();
    }

    private void CabecalhoPdf(IContainer container, Inquerito inquerito, FichaFisica ficha)
    {
        container.Column(col =>
        {
            // Faixa azul com título
            col.Item().Background("#0056b3").Padding(10).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text(inquerito.Titulo)
                        .FontSize(14).Bold().FontColor(Colors.White);
                    c.Item().Text($"Área: {inquerito.Area.Nome}")
                        .FontSize(9).FontColor("#b3d4ff");
                });
                row.ConstantItem(120).AlignRight().Column(c =>
                {
                    c.Item().Text($"Código: {ficha.CodigoUnico}")
                        .FontSize(11).Bold().FontColor(Colors.White);
                    c.Item().Text($"Gerado: {ficha.DataGeracao:dd/MM/yyyy}")
                        .FontSize(8).FontColor("#b3d4ff");
                });
            });

            // Linha separadora
            col.Item().PaddingTop(8).BorderBottom(1).BorderColor("#dee2e6").PaddingBottom(4);

            // Instruções
            col.Item().PaddingVertical(4).Text(
                "Instruções: Preencha esta ficha com uma caneta. Marque apenas uma opção por pergunta, exceto quando indicado o contrário.")
                .FontSize(8).Italic().FontColor("#6c757d");

            col.Item().PaddingBottom(6).BorderBottom(1).BorderColor("#dee2e6");
        });
    }

    private void CorpoPdf(IContainer container, List<Questao> questoes)
    {
        container.PaddingTop(8).Column(col =>
        {
            int num = 1;
            foreach (var questao in questoes)
            {
                col.Item().PaddingBottom(10).Column(q =>
                {
                    // Texto da questão
                    q.Item().Row(row =>
                    {
                        row.ConstantItem(20).Text($"{num}.").Bold().FontSize(10);
                        row.RelativeItem().Text(questao.Texto).Bold().FontSize(10);
                        if (questao.Obrigatoria)
                            row.ConstantItem(15).AlignRight().Text("*").FontColor("#dc3545").Bold();
                    });

                    q.Item().PaddingLeft(20).PaddingTop(4).Column(opcoes =>
                    {
                        var tipo = questao.TipoPergunta;

                        // EscolhaUnica ou EscolhaMultipla ou EscalaAvaliacao
                        if (tipo == Domain.Enums.TipoPergunta.EscolhaUnica ||
                            tipo == Domain.Enums.TipoPergunta.EscolhaMultipla ||
                            tipo == Domain.Enums.TipoPergunta.EscalaAvaliacao)
                        {
                            var label = tipo == Domain.Enums.TipoPergunta.EscolhaMultipla
                                ? "(pode marcar mais do que uma opção)"
                                : "(marque apenas uma opção)";
                            opcoes.Item().Text(label).FontSize(8).Italic().FontColor("#6c757d");

                            foreach (var opcao in questao.OpcoesResposta.OrderBy(o => o.Ordem))
                            {
                                opcoes.Item().PaddingTop(2).Row(row =>
                                {
                                    row.ConstantItem(18).Height(12).Width(12).AlignMiddle()
                                        .Border(1).BorderColor("#495057").Width(12).Height(12);
                                    row.RelativeItem().PaddingLeft(4).AlignMiddle()
                                        .Text(opcao.Texto).FontSize(9);
                                });
                            }
                        }
                        else // TextoLivre
                        {
                            opcoes.Item().PaddingTop(4).Column(lines =>
                            {
                                for (int i = 0; i < 3; i++)
                                    lines.Item().PaddingTop(6).BorderBottom(1).BorderColor("#adb5bd").Height(18);
                            });
                        }
                    });
                });
                num++;
            }

            // Aviso de campos obrigatórios
            col.Item().PaddingTop(4).Text("* Resposta obrigatória")
                .FontSize(8).Italic().FontColor("#6c757d");
        });
    }

    private void CorpoPdfComIndicadores(IContainer container, Inquerito inquerito)
    {
        container.PaddingTop(8).Column(col =>
        {
            int num = 1;
            
            // Criar lista de itens ordenáveis (indicadores e questões independentes)
            var itens = new List<(int Ordem, bool IsIndicador, GrupoQuestoes? Grupo, Questao? Questao)>();
            
            // Adicionar indicadores
            if (inquerito.GruposIndicadores != null)
            {
                foreach (var grupo in inquerito.GruposIndicadores)
                {
                    itens.Add((grupo.Ordem, true, grupo, null));
                }
            }
            
            // Adicionar questões independentes (usar OrdemGlobal se disponível)
            if (inquerito.Questoes != null)
            {
                foreach (var questao in inquerito.Questoes.Where(q => q.GrupoQuestoesId == null))
                {
                    var ordem = questao.OrdemGlobal ?? (questao.Ordem + 1000);
                    itens.Add((ordem, false, null, questao));
                }
            }
            
            // Ordenar todos os itens
            var itensOrdenados = itens.OrderBy(i => i.Ordem).ToList();
            
            // Renderizar na ordem correta
            foreach (var item in itensOrdenados)
            {
                if (item.IsIndicador && item.Grupo != null)
                {
                    // Renderizar indicador
                    var grupo = item.Grupo;
                    var indicadorNome = grupo.TituloPersonalizado ?? grupo.Indicador?.Nome ?? "Indicador";
                    col.Item().Background("#e9ecef").Padding(6).Text(indicadorNome)
                        .FontSize(11).Bold().FontColor("#495057");
                    
                    // Questões do indicador
                    var questoesIndicador = grupo.Questoes?.OrderBy(q => q.Ordem).ToList() ?? new List<Questao>();
                    foreach (var questao in questoesIndicador)
                    {
                        col.Item().PaddingBottom(8).Column(q =>
                        {
                            q.Item().Row(row =>
                            {
                                row.ConstantItem(25).Text($"{num}.").Bold().FontSize(10);
                                row.RelativeItem().Text(questao.Texto).Bold().FontSize(10);
                                if (questao.Obrigatoria)
                                    row.ConstantItem(15).AlignRight().Text("*").FontColor("#dc3545").Bold();
                            });

                            q.Item().PaddingLeft(25).PaddingTop(4).Column(opcoes =>
                            {
                                RenderizarOpcoesQuestao(opcoes, questao);
                            });
                        });
                        num++;
                    }
                    
                    col.Item().PaddingBottom(10); // Espaço entre indicadores
                }
                else if (item.Questao != null)
                {
                    // Renderizar questão independente
                    var questao = item.Questao;
                    col.Item().PaddingBottom(8).Column(q =>
                    {
                        q.Item().Row(row =>
                        {
                            row.ConstantItem(25).Text($"{num}.").Bold().FontSize(10);
                            row.RelativeItem().Text(questao.Texto).Bold().FontSize(10);
                            if (questao.Obrigatoria)
                                row.ConstantItem(15).AlignRight().Text("*").FontColor("#dc3545").Bold();
                        });

                        q.Item().PaddingLeft(25).PaddingTop(4).Column(opcoes =>
                        {
                            RenderizarOpcoesQuestao(opcoes, questao);
                        });
                    });
                    num++;
                }
            }

            // Aviso de campos obrigatórios
            col.Item().PaddingTop(4).Text("* Resposta obrigatória")
                .FontSize(8).Italic().FontColor("#6c757d");
        });
    }

    private void RenderizarOpcoesQuestao(ColumnDescriptor col, Questao questao)
    {
        var tipo = questao.TipoPergunta;

        // EscolhaUnica ou EscolhaMultipla ou EscalaAvaliacao
        if (tipo == Domain.Enums.TipoPergunta.EscolhaUnica ||
            tipo == Domain.Enums.TipoPergunta.EscolhaMultipla ||
            tipo == Domain.Enums.TipoPergunta.EscalaAvaliacao)
        {
            var label = tipo == Domain.Enums.TipoPergunta.EscolhaMultipla
                ? "(pode marcar mais do que uma opção)"
                : "(marque apenas uma opção)";
            col.Item().Text(label).FontSize(8).Italic().FontColor("#6c757d");

            foreach (var opcao in questao.OpcoesResposta.OrderBy(o => o.Ordem))
            {
                col.Item().PaddingTop(2).Row(row =>
                {
                    row.ConstantItem(18).Height(12).Width(12).AlignMiddle()
                        .Border(1).BorderColor("#495057").Width(12).Height(12);
                    row.RelativeItem().PaddingLeft(4).AlignMiddle()
                        .Text(opcao.Texto).FontSize(9);
                });
            }
        }
        else // TextoLivre
        {
            col.Item().PaddingTop(4).Column(lines =>
            {
                for (int i = 0; i < 3; i++)
                    lines.Item().PaddingTop(6).BorderBottom(1).BorderColor("#adb5bd").Height(18);
            });
        }
    }

    private void RodapePdf(IContainer container, FichaFisica ficha)
    {
        container.Column(col =>
        {
            col.Item().BorderTop(1).BorderColor("#dee2e6").PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(
                    "RNT - Rede Nacional de Transporte de Electricidade | Plataforma de Inquéritos")
                    .FontSize(7).FontColor("#6c757d");
                row.ConstantItem(120).AlignRight()
                    .Text(ficha.CodigoUnico).FontSize(7).Bold().FontColor("#0056b3");
            });
        });
    }

    private async Task<int> ContarFichasExistentesAsync(int inqueritoId)
    {
        var fichas = await _unitOfWork.FichasFisicas.GetByInqueritoAsync(inqueritoId);
        return fichas.Count();
    }

    // ── GERAÇÃO DE FICHAS POR ÁREA ────────────────────────────────────────────

    /// <summary>
    /// Gera fichas para todas as áreas do inquérito baseado no TotalColaboradores de cada área
    /// </summary>
    public async Task<Dictionary<int, List<string>>> GerarFichasPorAreaAsync(int inqueritoId)
    {
        await _semaphore.WaitAsync();
        try
        {
            _logger.LogInformation("=== INÍCIO GerarFichasPorAreaAsync === InqueritoId: {InqueritoId}", inqueritoId);
            
            var inquerito = await _unitOfWork.Inqueritos.GetByIdAsync(inqueritoId);
            if (inquerito == null)
                throw new Exception("Inquérito não encontrado");

            // Buscar todas as áreas ativas com TotalColaboradores > 0
            var areas = await _unitOfWork.Areas.GetAllAsync();
            var areasAtivas = areas.Where(a => a.Ativa && a.TotalColaboradores > 0).ToList();

            if (!areasAtivas.Any())
                throw new Exception("Nenhuma área configurada com colaboradores. Configure o número de colaboradores em cada área primeiro.");

            var resultado = new Dictionary<int, List<string>>();

            foreach (var area in areasAtivas)
            {
                var codigos = await GerarFichasParaAreaAsync(inqueritoId, area.Id, area.TotalColaboradores);
                resultado[area.Id] = codigos;
                
                _logger.LogInformation("Área {AreaNome}: {Quantidade} fichas geradas", area.Nome, codigos.Count);
            }

            _logger.LogInformation("=== FIM GerarFichasPorAreaAsync === Total de áreas: {Count}", resultado.Count);
            return resultado;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Gera fichas para uma área específica
    /// </summary>
    public async Task<List<string>> GerarFichasParaAreaAsync(int inqueritoId, int areaId, int quantidade, bool apagarExistentes = false)
    {
        await _semaphore.WaitAsync();
        try
        {
            _logger.LogInformation("Gerando {Quantidade} fichas para Inquerito {InqueritoId}, Area {AreaId}, ApagarExistentes: {Apagar}", 
                quantidade, inqueritoId, areaId, apagarExistentes);
            
            var area = await _unitOfWork.Areas.GetByIdAsync(areaId);
            if (area == null)
                throw new Exception("Área não encontrada");

            // Se deve apagar fichas existentes, fazer isso primeiro
            if (apagarExistentes)
            {
                var fichasParaApagar = await _unitOfWork.FichasFisicas.GetByInqueritoAndAreaAsync(inqueritoId, areaId);
                var fichasList = fichasParaApagar.ToList();
                
                if (fichasList.Any())
                {
                    await _unitOfWork.FichasFisicas.DeleteRangeAsync(fichasList);
                    await _unitOfWork.SaveChangesAsync();
                    _logger.LogInformation("Apagadas {Count} fichas existentes da área {AreaId}", fichasList.Count, areaId);
                }
            }

            var fichas = new List<FichaFisica>();
            var codigosGerados = new List<string>();

            // Obter o número sequencial inicial para esta área
            var fichasExistentes = await _unitOfWork.FichasFisicas.GetByInqueritoAndAreaAsync(inqueritoId, areaId);
            var sequencialInicial = fichasExistentes.Count() + 1;

            for (int i = 0; i < quantidade; i++)
            {
                var seq = sequencialInicial + i;
                // Código: CODIGOAREA-ANO-SEQ (ex: DTEC-2026-0001)
                var codigo = $"{area.Codigo}-{DateTime.Now.Year}-{seq:D4}";

                var ficha = new FichaFisica
                {
                    InqueritoId = inqueritoId,
                    AreaId = areaId,
                    CodigoUnico = codigo,
                    DataGeracao = DateTime.UtcNow
                };

                fichas.Add(ficha);
                codigosGerados.Add(codigo);
            }

            await _unitOfWork.FichasFisicas.AddRangeAsync(fichas);
            await _unitOfWork.SaveChangesAsync();
            
            return codigosGerados;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Gera PDF separado para cada área
    /// </summary>
    public async Task<Dictionary<int, byte[]>> GerarPdfsPorAreaAsync(int inqueritoId)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var areas = await _unitOfWork.Areas.GetAllAsync();
        var areasComFichas = areas.Where(a => a.FichasFisicas?.Any(f => f.InqueritoId == inqueritoId) == true).ToList();

        var resultado = new Dictionary<int, byte[]>();

        foreach (var area in areasComFichas)
        {
            var fichas = (await _unitOfWork.FichasFisicas.GetByInqueritoAndAreaAsync(inqueritoId, area.Id)).ToList();
            if (fichas.Any())
            {
                var pdf = GerarDocumentoPdf(inquerito, fichas);
                resultado[area.Id] = pdf;
            }
        }

        return resultado;
    }

    /// <summary>
    /// Gera PDF para uma área específica
    /// </summary>
    public async Task<byte[]> GerarPdfPorAreaAsync(int inqueritoId, int areaId)
    {
        var inquerito = await _unitOfWork.Inqueritos.GetWithQuestoesAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var fichas = (await _unitOfWork.FichasFisicas.GetByInqueritoAndAreaAsync(inqueritoId, areaId)).ToList();
        if (!fichas.Any())
            throw new Exception("Nenhuma ficha encontrada para esta área");

        return GerarDocumentoPdf(inquerito, fichas);
    }

    // ── UPLOAD E TRANSCRIÇÃO DE FICHAS ────────────────────────────────────────

    /// <summary>
    /// Faz upload do PDF preenchido de uma ficha física
    /// </summary>
    public async Task UploadFichaPreenchidaAsync(int fichaId, byte[] pdfPreenchido, string recebidoPor)
    {
        var ficha = await _unitOfWork.FichasFisicas.GetByIdAsync(fichaId);
        if (ficha == null)
            throw new Exception("Ficha não encontrada");

        ficha.PdfPreenchido = pdfPreenchido;
        ficha.DataRecebimento = DateTime.UtcNow;
        ficha.RecebidoPor = recebidoPor;
        ficha.Preenchida = true;

        await _unitOfWork.FichasFisicas.UpdateAsync(ficha);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Ficha {Codigo} recebida por {RecebidoPor}", ficha.CodigoUnico, recebidoPor);
    }

    /// <summary>
    /// Marca uma ficha como transcrita e associa à resposta
    /// </summary>
    public async Task MarcarFichaTranscritaAsync(int fichaId, int respostaInqueritoId)
    {
        var ficha = await _unitOfWork.FichasFisicas.GetByIdAsync(fichaId);
        if (ficha == null)
            throw new Exception("Ficha não encontrada");

        ficha.RespostasTranscritas = true;
        ficha.RespostaInqueritoId = respostaInqueritoId;
        ficha.DataPreenchimento = DateTime.UtcNow;

        await _unitOfWork.FichasFisicas.UpdateAsync(ficha);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Ficha {Codigo} transcrita com RespostaId {RespostaId}", 
            ficha.CodigoUnico, respostaInqueritoId);
    }

    /// <summary>
    /// Obtém estatísticas de fichas por área para um inquérito
    /// </summary>
    public async Task<List<EstatisticaFichasAreaDto>> GetEstatisticasPorAreaAsync(int inqueritoId)
    {
        var areas = await _unitOfWork.Areas.GetAllAsync();
        var estatisticas = new List<EstatisticaFichasAreaDto>();

        foreach (var area in areas.Where(a => a.Ativa))
        {
            var fichas = await _unitOfWork.FichasFisicas.GetByInqueritoAndAreaAsync(inqueritoId, area.Id);
            var listaFichas = fichas.ToList();

            estatisticas.Add(new EstatisticaFichasAreaDto
            {
                AreaId = area.Id,
                AreaNome = area.Nome,
                AreaCodigo = area.Codigo,
                TotalColaboradores = area.TotalColaboradores,
                TotalFichasGeradas = listaFichas.Count,
                FichasRecebidas = listaFichas.Count(f => f.Preenchida),
                FichasTranscritas = listaFichas.Count(f => f.RespostasTranscritas),
                TaxaParticipacao = area.TotalColaboradores > 0 
                    ? (decimal)listaFichas.Count(f => f.Preenchida) / area.TotalColaboradores * 100 
                    : 0
            });
        }

        return estatisticas.OrderBy(e => e.AreaNome).ToList();
    }
}


