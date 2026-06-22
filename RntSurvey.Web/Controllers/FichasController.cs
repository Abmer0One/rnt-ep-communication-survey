using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.Interfaces;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

[Authorize(Policy = "AdminOrGestor")]
public class FichasController : Controller
{
    private readonly IFichaFisicaService _fichaService;
    private readonly IInqueritoService _inqueritoService;
    private readonly IAreaService _areaService;
    private readonly ILogger<FichasController> _logger;

    public FichasController(
        IFichaFisicaService fichaService,
        IInqueritoService inqueritoService,
        IAreaService areaService,
        ILogger<FichasController> logger)
    {
        _fichaService = fichaService;
        _inqueritoService = inqueritoService;
        _areaService = areaService;
        _logger = logger;
    }

    // GET: Fichas/Gerar/5 (inqueritoId)
    public async Task<IActionResult> Gerar(int id)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id);
        if (inquerito == null)
            return NotFound();

        var fichasExistentes = await _fichaService.CountByInqueritoAsync(id);
        
        ViewBag.Inquerito = inquerito;
        ViewBag.FichasExistentes = fichasExistentes;
        return View();
    }

    // POST: Fichas/Gerar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Gerar(int inqueritoId, int quantidade, bool apagarExistentes = false)
    {
        _logger.LogInformation("=== CONTROLLER Gerar POST === InqueritoId: {Id}, Quantidade: {Qtd}, ApagarExistentes: {Apagar}", inqueritoId, quantidade, apagarExistentes);
        
        if (quantidade <= 0 || quantidade > 500)
        {
            TempData["Erro"] = "A quantidade deve estar entre 1 e 500 fichas.";
            return RedirectToAction(nameof(Gerar), new { id = inqueritoId });
        }

        try
        {
            var codigos = await _fichaService.GerarFichasAsync(inqueritoId, quantidade, apagarExistentes);
            
            TempData["Sucesso"] = $"{codigos.Count} fichas geradas com sucesso.";
            TempData["InqueritoId"] = inqueritoId;
            
            _logger.LogInformation("=== CONTROLLER === Fichas geradas: {Count}", codigos.Count);
            return RedirectToAction(nameof(Download), new { inqueritoId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar fichas");
            TempData["Erro"] = "Erro ao gerar fichas: " + ex.Message;
            return RedirectToAction(nameof(Gerar), new { id = inqueritoId });
        }
    }

    // GET: Fichas/Download/5 — página de confirmação + botão download
    public async Task<IActionResult> Download(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            return NotFound();

        ViewBag.Inquerito = inquerito;
        return View();
    }

    // GET: Fichas/DownloadPdf/5 — download direto do PDF
    public async Task<IActionResult> DownloadPdf(int inqueritoId)
    {
        try
        {
            var inquerito = await _inqueritoService.GetByIdAsync(inqueritoId);
            if (inquerito == null)
                return NotFound();

            var pdf = await _fichaService.GerarPdfTodasAsync(inqueritoId);
            var nomeArquivo = $"Fichas_{inquerito.Titulo.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
            return File(pdf, "application/pdf", nomeArquivo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar PDF");
            TempData["Erro"] = "Erro ao gerar PDF: " + ex.Message;
            return RedirectToAction("Details", "Inqueritos", new { id = inqueritoId });
        }
    }

    // ═════════════════════════════════════════════════════════════════════════
    // NOVOS MÉTODOS - FICHAS POR ÁREA
    // ═════════════════════════════════════════════════════════════════════════

    // GET: Fichas/GerarPorArea/5
    public async Task<IActionResult> GerarPorArea(int id)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id);
        if (inquerito == null)
            return NotFound();

        var areas = await _areaService.GetAllAsync();
        ViewBag.Inquerito = inquerito;
        ViewBag.Areas = areas.Where(a => a.Ativa).OrderBy(a => a.Nome).ToList();
        
        return View();
    }

    // POST: Fichas/GerarPorArea
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GerarPorAreaPost(int inqueritoId, int? areaId, bool apagarExistentes = false)
    {
        try
        {
            if (areaId.HasValue)
            {
                // Gerar fichas para uma área específica
                var area = await _areaService.GetByIdAsync(areaId.Value);
                if (area == null)
                {
                    TempData["Erro"] = "Área não encontrada.";
                    return RedirectToAction(nameof(GerarPorArea), new { id = inqueritoId });
                }

                if (area.TotalColaboradores == 0)
                {
                    TempData["Erro"] = "Esta área não tem colaboradores configurados.";
                    return RedirectToAction(nameof(GerarPorArea), new { id = inqueritoId });
                }

                var codigos = await _fichaService.GerarFichasParaAreaAsync(inqueritoId, areaId.Value, area.TotalColaboradores, apagarExistentes);
                TempData["Sucesso"] = $"{codigos.Count} fichas geradas para a área {area.Nome}.";
            }
            else
            {
                // Gerar fichas para todas as áreas (comportamento anterior)
                var resultado = await _fichaService.GerarFichasPorAreaAsync(inqueritoId);
                var totalFichas = resultado.Values.Sum(l => l.Count);
                TempData["Sucesso"] = $"{totalFichas} fichas geradas para {resultado.Count} áreas.";
            }
            
            return RedirectToAction(nameof(DownloadPorArea), new { inqueritoId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar fichas por área");
            TempData["Erro"] = "Erro ao gerar fichas: " + ex.Message;
            return RedirectToAction(nameof(GerarPorArea), new { id = inqueritoId });
        }
    }

    // GET: Fichas/DownloadPorArea/5
    public async Task<IActionResult> DownloadPorArea(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            return NotFound();

        var estatisticas = await _fichaService.GetEstatisticasPorAreaAsync(inqueritoId);
        
        ViewBag.Inquerito = inquerito;
        ViewBag.Estatisticas = estatisticas;
        
        return View();
    }

    // GET: Fichas/DownloadPdfPorArea
    public async Task<IActionResult> DownloadPdfPorArea(int inqueritoId, int areaId)
    {
        try
        {
            var inquerito = await _inqueritoService.GetByIdAsync(inqueritoId);
            var area = await _areaService.GetByIdAsync(areaId);
            
            if (inquerito == null || area == null)
                return NotFound();

            var pdf = await _fichaService.GerarPdfPorAreaAsync(inqueritoId, areaId);
            var nomeArquivo = $"Fichas_{area.Codigo}_{inquerito.Titulo.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
            
            return File(pdf, "application/pdf", nomeArquivo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar PDF por área");
            TempData["Erro"] = "Erro ao gerar PDF: " + ex.Message;
            return RedirectToAction(nameof(DownloadPorArea), new { inqueritoId });
        }
    }

    // GET: Fichas/Receber/5
    public async Task<IActionResult> Receber(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            return NotFound();

        var estatisticas = await _fichaService.GetEstatisticasPorAreaAsync(inqueritoId);
        
        ViewBag.Inquerito = inquerito;
        ViewBag.Estatisticas = estatisticas;
        
        return View();
    }

    // POST: Fichas/Upload
    [HttpPost]
    public async Task<IActionResult> Upload(int fichaId, IFormFile pdfFile)
    {
        try
        {
            if (pdfFile == null || pdfFile.Length == 0)
            {
                return Json(new { success = false, message = "Nenhum arquivo selecionado." });
            }

            using var ms = new MemoryStream();
            await pdfFile.CopyToAsync(ms);
            var pdfBytes = ms.ToArray();

            var recebidoPor = User.FindFirst(ClaimTypes.Name)?.Value ?? "Sistema";
            await _fichaService.UploadFichaPreenchidaAsync(fichaId, pdfBytes, recebidoPor);

            return Json(new { success = true, message = "Ficha recebida com sucesso!" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer upload da ficha");
            return Json(new { success = false, message = "Erro: " + ex.Message });
        }
    }

    // GET: Fichas/Transcrever/5
    public async Task<IActionResult> Transcrever(int fichaId)
    {
        var ficha = await _fichaService.GetEstatisticasPorAreaAsync(0); // Precisamos de um método para buscar ficha por ID
        // Por enquanto, vamos redirecionar para o inquérito
        return RedirectToAction("Details", "Inqueritos", new { id = 1 });
    }

    // GET: Fichas/Estatisticas/5
    public async Task<IActionResult> Estatisticas(int inqueritoId)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(inqueritoId);
        if (inquerito == null)
            return NotFound();

        var estatisticas = await _fichaService.GetEstatisticasPorAreaAsync(inqueritoId);
        
        ViewBag.Inquerito = inquerito;
        return View(estatisticas);
    }
}
