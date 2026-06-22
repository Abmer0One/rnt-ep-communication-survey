using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

[Authorize]
public class ResultadosController : Controller
{
    private readonly IRespostaService _respostaService;
    private readonly IInqueritoService _inqueritoService;
    private readonly IDashboardService _dashboardService;
    private readonly IIndicadorResultadoService _indicadorResultadoService;
    private readonly IExportService _exportService;

    public ResultadosController(
        IRespostaService respostaService,
        IInqueritoService inqueritoService,
        IDashboardService dashboardService,
        IIndicadorResultadoService indicadorResultadoService,
        IExportService exportService)
    {
        _respostaService = respostaService;
        _inqueritoService = inqueritoService;
        _dashboardService = dashboardService;
        _indicadorResultadoService = indicadorResultadoService;
        _exportService = exportService;
    }

    // GET: Resultados
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Index()
    {
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userAreaIdClaim = User.FindFirst("AreaId")?.Value;
        
        int? areaId = null;
        if (userRole == "Gestor" && !string.IsNullOrEmpty(userAreaIdClaim))
        {
            areaId = int.Parse(userAreaIdClaim);
        }

        var inqueritosResumo = await _dashboardService.GetInqueritosResumoAsync(areaId);
        return View(inqueritosResumo);
    }

    // GET: Resultados/Details/5
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id.Value);
        if (inquerito == null)
            return NotFound();

        // Verificar permissão para Gestor
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userAreaIdClaim = User.FindFirst("AreaId")?.Value;
        
        if (userRole == "Gestor" && !string.IsNullOrEmpty(userAreaIdClaim))
        {
            var userAreaId = int.Parse(userAreaIdClaim);
            if (inquerito.AreaId != userAreaId)
            {
                return Forbid();
            }
        }

        var resultados = await _respostaService.GetResultadosByInqueritoAsync(id.Value);
        var totalRespostas = await _respostaService.CountByInqueritoAsync(id.Value);

        // Buscar resultados de indicadores se o inquérito usar indicadores
        if (inquerito.TemIndicadores)
        {
            var resultadosIndicadores = await _indicadorResultadoService.GetResultadosPorInqueritoAsync(id.Value);
            ViewBag.ResultadosIndicadores = resultadosIndicadores;
        }

        ViewBag.Inquerito = inquerito;
        ViewBag.TotalRespostas = totalRespostas;

        return View(resultados);
    }

    // GET: Resultados/Respostas/5
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Respostas(int? id)
    {
        if (id == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id.Value);
        if (inquerito == null)
            return NotFound();

        // Verificar permissão para Gestor
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userAreaIdClaim = User.FindFirst("AreaId")?.Value;
        
        if (userRole == "Gestor" && !string.IsNullOrEmpty(userAreaIdClaim))
        {
            var userAreaId = int.Parse(userAreaIdClaim);
            if (inquerito.AreaId != userAreaId)
            {
                return Forbid();
            }
        }

        var respostas = await _respostaService.GetByInqueritoAsync(id.Value);
        ViewBag.Inquerito = inquerito;

        return View(respostas);
    }

    // GET: Resultados/Export/5
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Export(int? id, string tipo = "resultados")
    {
        if (id == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id.Value);
        if (inquerito == null)
            return NotFound();

        // Verificar permissão para Gestor
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var userAreaIdClaim = User.FindFirst("AreaId")?.Value;
        
        if (userRole == "Gestor" && !string.IsNullOrEmpty(userAreaIdClaim))
        {
            var userAreaId = int.Parse(userAreaIdClaim);
            if (inquerito.AreaId != userAreaId)
            {
                return Forbid();
            }
        }

        try
        {
            byte[] fileBytes;
            string fileName;

            if (tipo == "resultados")
            {
                fileBytes = await _exportService.ExportResultadosToPdfAsync(id.Value);
                fileName = $"Resultados_{inquerito.Titulo.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
            }
            else
            {
                fileBytes = await _exportService.ExportRespostasToPdfAsync(id.Value);
                fileName = $"Respostas_{inquerito.Titulo.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";
            }

            return File(fileBytes, "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            TempData["Erro"] = $"Erro ao exportar: {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
