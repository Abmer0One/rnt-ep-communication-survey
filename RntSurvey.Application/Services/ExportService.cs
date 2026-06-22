using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RntSurvey.Application.Interfaces;

namespace RntSurvey.Application.Services;

public class ExportService : IExportService
{
    private readonly IRespostaService _respostaService;
    private readonly IInqueritoService _inqueritoService;
    private readonly IIndicadorResultadoService _indicadorResultadoService;

    public ExportService(
        IRespostaService respostaService, 
        IInqueritoService inqueritoService,
        IIndicadorResultadoService indicadorResultadoService)
    {
        _respostaService = respostaService;
        _inqueritoService = inqueritoService;
        _indicadorResultadoService = indicadorResultadoService;
    }

    public async Task<byte[]> ExportRespostasToPdfAsync(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var respostas = await _respostaService.GetByInqueritoAsync(inqueritoId);
        var respostasList = respostas.ToList();
        var totalRespostas = await _respostaService.CountByInqueritoAsync(inqueritoId);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col => ComposeHeader(col, inquerito.Titulo, "Relatório de Respostas"));

                page.Content().Column(col => ComposeRespostasContent(col, inquerito, respostasList, totalRespostas));

                page.Footer().Column(col => ComposeFooter(col));
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> ExportResultadosToPdfAsync(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            throw new Exception("Inquérito não encontrado");

        var resultados = await _respostaService.GetResultadosByInqueritoAsync(inqueritoId);
        var totalRespostas = await _respostaService.CountByInqueritoAsync(inqueritoId);
        var indicadores = await _indicadorResultadoService.GetResultadosPorInqueritoAsync(inqueritoId);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col => ComposeHeader(col, inquerito.Titulo, "Relatório de Resultados"));

                page.Content().Column(col => ComposeResultadosContent(col, inquerito, resultados.ToList(), totalRespostas, indicadores));

                page.Footer().Column(col => ComposeFooter(col));
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeHeader(ColumnDescriptor column, string titulo, string subtitulo)
    {
        column.Item().Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(titulo)
                    .Bold()
                    .FontSize(18)
                    .FontColor(Colors.Blue.Medium);

                col.Item().Text(subtitulo)
                    .FontSize(12)
                    .FontColor(Colors.Grey.Medium);

                col.Item().LineHorizontal(1).LineColor(Colors.Blue.Medium);
            });
        });
    }

    private void ComposeRespostasContent(ColumnDescriptor column, 
        DTOs.Inquerito.InqueritoDetailDto inquerito, 
        List<DTOs.Resposta.RespostaInqueritoDto> respostas,
        int totalRespostas)
    {
        // Resumo do Inquérito
        ComposeResumoInquerito(column, inquerito, totalRespostas);

        column.Item().PaddingVertical(10);

        // Detalhes das Respostas
        column.Item().Text("Detalhes das Respostas")
            .Bold()
            .FontSize(14)
            .FontColor(Colors.Blue.Darken2);

        column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

        if (respostas.Any())
        {
            foreach (var resposta in respostas)
            {
                ComposeRespostaDetalhe(column, resposta, inquerito);
            }
        }
        else
        {
            column.Item().Text("Nenhuma resposta registada.")
                .Italic()
                .FontColor(Colors.Grey.Medium);
        }
    }

    private void ComposeResultadosContent(ColumnDescriptor column,
        DTOs.Inquerito.InqueritoDetailDto inquerito,
        List<DTOs.Resposta.ResultadoQuestaoDto> resultados,
        int totalRespostas,
        List<DTOs.Indicador.IndicadorResultadoDto> indicadores)
    {
        // Resumo do Inquérito
        ComposeResumoInquerito(column, inquerito, totalRespostas);

        column.Item().PaddingVertical(10);

        // Resultados por Indicadores (se houver)
        if (indicadores.Any())
        {
            column.Item().Text("Resultados por Indicador")
                .Bold()
                .FontSize(14)
                .FontColor(Colors.Blue.Darken2);

            column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

            foreach (var indicador in indicadores)
            {
                ComposeIndicadorResultado(column, indicador);
            }

            column.Item().PaddingVertical(10);
        }

        // Resultados por Questão
        column.Item().Text("Resultados por Questão")
            .Bold()
            .FontSize(14)
            .FontColor(Colors.Blue.Darken2);

        column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

        foreach (var resultado in resultados)
        {
            ComposeQuestaoResultado(column, resultado);
        }
    }

    private void ComposeResumoInquerito(ColumnDescriptor column, 
        DTOs.Inquerito.InqueritoDetailDto inquerito, 
        int totalRespostas)
    {
        column.Item().Text("Resumo do Inquérito")
            .Bold()
            .FontSize(14)
            .FontColor(Colors.Blue.Darken2);

        column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

        column.Item().PaddingVertical(5).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Título:").Bold();
                    r.RelativeItem().Text(inquerito.Titulo);
                });

                if (!string.IsNullOrEmpty(inquerito.Descricao))
                {
                    col.Item().Row(r =>
                    {
                        r.ConstantItem(120).Text("Descrição:").Bold();
                        r.RelativeItem().Text(inquerito.Descricao);
                    });
                }

                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Área:").Bold();
                    r.RelativeItem().Text(inquerito.AreaNome);
                });

                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Período:").Bold();
                    r.RelativeItem().Text($"{inquerito.DataInicio:dd/MM/yyyy} a {inquerito.DataFim:dd/MM/yyyy}");
                });

                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Status:").Bold();
                    r.RelativeItem().Text(inquerito.Ativo ? "Ativo" : "Inativo");
                });

                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Total de Questões:").Bold();
                    r.RelativeItem().Text(inquerito.Questoes.Count.ToString());
                });

                col.Item().Row(r =>
                {
                    r.ConstantItem(120).Text("Total de Respostas:").Bold();
                    r.RelativeItem().Text(totalRespostas.ToString());
                });

                if (inquerito.TemIndicadores)
                {
                    col.Item().Row(r =>
                    {
                        r.ConstantItem(120).Text("Indicadores:").Bold();
                        r.RelativeItem().Text(inquerito.GruposIndicadores.Count.ToString());
                    });
                }
            });
        });
    }

    private void ComposeRespostaDetalhe(ColumnDescriptor column, 
        DTOs.Resposta.RespostaInqueritoDto resposta,
        DTOs.Inquerito.InqueritoDetailDto inquerito)
    {
        column.Item()
            .Border(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(10)
            .Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Resposta #{resposta.Id}")
                        .Bold()
                        .FontColor(Colors.Blue.Darken1);

                    row.ConstantItem(150).Text(resposta.DataResposta.ToString("dd/MM/yyyy HH:mm"))
                        .AlignRight();
                });

                col.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Origem: {(resposta.IsFichaFisica ? "Ficha Física" : "Online")}")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Medium);
                });

                col.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                foreach (var detalhe in resposta.RespostasDetalhe)
                {
                    col.Item().PaddingTop(3).Row(row =>
                    {
                        row.ConstantItem(200).Text(detalhe.QuestaoTexto).Bold().FontSize(9);
                        row.RelativeItem().Text(detalhe.OpcaoRespostaTexto ?? detalhe.ValorTexto ?? detalhe.ValorNumerico?.ToString() ?? "-")
                            .FontSize(9);
                    });
                }
            });

        column.Item().PaddingVertical(5);
    }

    private void ComposeIndicadorResultado(ColumnDescriptor column, DTOs.Indicador.IndicadorResultadoDto indicador)
    {
        column.Item()
            .Border(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(10)
            .Column(col =>
            {
                col.Item().Text(indicador.IndicadorNome)
                    .Bold()
                    .FontSize(12)
                    .FontColor(Colors.Blue.Darken1);

                if (!string.IsNullOrEmpty(indicador.Descricao))
                {
                    col.Item().Text(indicador.Descricao)
                        .FontSize(9)
                        .FontColor(Colors.Grey.Medium);
                }

                col.Item().PaddingTop(5).Row(row =>
                {
                    row.ConstantItem(100).Text("Média Geral:").Bold().FontSize(9);
                    row.RelativeItem().Text($"{indicador.ValorCalculado:F2} / {indicador.ValorMaximo}")
                        .FontSize(9);
                });

                col.Item().Row(row =>
                {
                    row.ConstantItem(100).Text("Total Respostas:").Bold().FontSize(9);
                    row.RelativeItem().Text(indicador.TotalRespostas.ToString())
                        .FontSize(9);
                });

                // Detalhes por questão
                if (indicador.Questoes.Any())
                {
                    col.Item().PaddingTop(5).Text("Detalhes por Questão:")
                        .Bold()
                        .FontSize(10);

                    foreach (var questao in indicador.Questoes)
                    {
                        col.Item().PaddingTop(3).Row(row =>
                        {
                            row.RelativeItem().Text(questao.QuestaoTexto)
                                .FontSize(8);
                            row.ConstantItem(80).Text($"Média: {questao.MediaRespostas:F2}")
                                .FontSize(8)
                                .AlignRight();
                        });
                    }
                }
            });

        column.Item().PaddingVertical(5);
    }

    private void ComposeQuestaoResultado(ColumnDescriptor column, DTOs.Resposta.ResultadoQuestaoDto resultado)
    {
        column.Item()
            .Border(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(10)
            .Column(col =>
            {
                col.Item().Text(resultado.QuestaoTexto)
                    .Bold()
                    .FontSize(11)
                    .FontColor(Colors.Blue.Darken1);

                col.Item().Row(row =>
                {
                    row.ConstantItem(100).Text("Tipo:").Bold().FontSize(9);
                    row.RelativeItem().Text(resultado.TipoPergunta).FontSize(9);
                    row.ConstantItem(100).Text("Respostas:").Bold().FontSize(9);
                    row.ConstantItem(50).Text(resultado.TotalRespostas.ToString()).FontSize(9);
                });

                if (resultado.ResumoOpcoes.Any())
                {
                    col.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(3).Row(row =>
                    {
                        row.RelativeItem().Text("Opção").Bold().FontSize(9);
                        row.ConstantItem(80).Text("Qtd").Bold().FontSize(9).AlignCenter();
                        row.ConstantItem(60).Text("%").Bold().FontSize(9).AlignRight();
                    });

                    foreach (var opcao in resultado.ResumoOpcoes.OrderByDescending(o => o.Quantidade))
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text(opcao.OpcaoTexto).FontSize(9);
                            row.ConstantItem(80).Text(opcao.Quantidade.ToString()).FontSize(9).AlignCenter();
                            row.ConstantItem(60).Text($"{opcao.Percentagem:F1}%").FontSize(9).AlignRight();
                        });
                    }
                }
                else if (resultado.RespostasTexto?.Any() == true)
                {
                    col.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);

                    foreach (var texto in resultado.RespostasTexto.Take(10))
                    {
                        col.Item().PaddingTop(3).Column(c =>
                        {
                            c.Item().Text(texto.Texto).FontSize(9);
                            c.Item().Text(texto.DataResposta.ToString("dd/MM/yyyy"))
                                .FontSize(8)
                                .FontColor(Colors.Grey.Medium);
                        });
                    }

                    if (resultado.RespostasTexto.Count > 10)
                    {
                        col.Item().PaddingTop(3)
                            .Text($"... e mais {resultado.RespostasTexto.Count - 10} respostas")
                            .Italic()
                            .FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                    }
                }
            });

        column.Item().PaddingVertical(5);
    }

    private void ComposeFooter(ColumnDescriptor column)
    {
        column.Item().AlignCenter().Text(text =>
        {
            text.Span("Gerado em ").FontSize(8).FontColor(Colors.Grey.Medium);
            text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(8).FontColor(Colors.Grey.Medium);
            text.Span(" | Plataforma de Inquéritos RNT-EP").FontSize(8).FontColor(Colors.Grey.Medium);
        });
    }
}
