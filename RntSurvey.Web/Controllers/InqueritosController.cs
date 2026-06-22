using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Inquerito;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Enums;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

[Authorize(Roles = "Admin,Gestor")]
public class InqueritosController : Controller
{
    private readonly IInqueritoService _inqueritoService;
    private readonly IAreaService _areaService;
    private readonly IIndicadorService _indicadorService;
    private readonly TokenAcessoPublicoService _tokenService;
    private readonly AuditService _auditService;

    public InqueritosController(IInqueritoService inqueritoService, IAreaService areaService, IIndicadorService indicadorService, TokenAcessoPublicoService tokenService, AuditService auditService)
    {
        _inqueritoService = inqueritoService;
        _areaService = areaService;
        _indicadorService = indicadorService;
        _tokenService = tokenService;
        _auditService = auditService;
    }

    public async Task<IActionResult> Index()
    {
        var userRole = User.FindFirstValue(ClaimTypes.Role);
        var areaId = User.FindFirstValue("AreaId");

        IEnumerable<Application.DTOs.Inquerito.InqueritoDto> inqueritos;
        
        if (userRole == "Admin")
        {
            inqueritos = await _inqueritoService.GetAllAsync();
        }
        else
        {
            var areaIdInt = string.IsNullOrEmpty(areaId) ? 0 : int.Parse(areaId);
            inqueritos = await _inqueritoService.GetByAreaAsync(areaIdInt);
        }

        return View(inqueritos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id);
        if (inquerito == null)
            return NotFound();
        return View(inquerito);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GerarTokenAcesso(int inqueritoId, int? maximoSubmissoes, DateTime? dataExpiracao, string? descricao)
    {
        var dto = new TokenAcessoPublicoCreateDto
        {
            InqueritoId = inqueritoId,
            MaximoSubmissoes = maximoSubmissoes,
            DataExpiracao = dataExpiracao,
            Descricao = descricao
        };

        await _tokenService.CreateAsync(dto);
        return RedirectToAction(nameof(Details), new { id = inqueritoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DesativarToken(int tokenId, int inqueritoId)
    {
        await _tokenService.DesativarTokenAsync(tokenId);
        return RedirectToAction(nameof(Details), new { id = inqueritoId });
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Areas = await _areaService.GetAtivasAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InqueritoCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Areas = await _areaService.GetAtivasAsync();
            return View(dto);
        }

        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var inquerito = await _inqueritoService.CreateAsync(dto, userId);
            
            // Registrar log de auditoria
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Create,
                entidade: "Inquerito",
                entidadeId: inquerito.Id,
                descricao: $"Inquérito '{dto.Titulo}' criado"
            );
            
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Areas = await _areaService.GetAtivasAsync();
            return View(dto);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var inquerito = await _inqueritoService.GetByIdAsync(id);
        if (inquerito == null)
            return NotFound();

        ViewBag.Areas = await _areaService.GetAtivasAsync();

        var dto = new InqueritoUpdateDto
        {
            Id = inquerito.Id,
            Titulo = inquerito.Titulo,
            Descricao = inquerito.Descricao,
            TextoBoasVindas = inquerito.TextoBoasVindas,
            TextoEnquadramento = inquerito.TextoEnquadramento,
            AreaId = inquerito.AreaId,
            DataInicio = inquerito.DataInicio,
            DataFim = inquerito.DataFim,
            Ativo = inquerito.Ativo
        };
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InqueritoUpdateDto dto)
    {
        if (id != dto.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Areas = await _areaService.GetAtivasAsync();
            return View(dto);
        }

        try
        {
            await _inqueritoService.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Areas = await _areaService.GetAtivasAsync();
            return View(dto);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var inquerito = await _inqueritoService.GetByIdAsync(id);
        if (inquerito == null)
            return NotFound();
        return View(inquerito);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _inqueritoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var inquerito = await _inqueritoService.GetByIdAsync(id);
            return View(inquerito);
        }
    }

    // Ações para Indicadores
    public async Task<IActionResult> ConfigurarIndicadores(int id)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id);
        if (inquerito == null)
            return NotFound();

        ViewBag.IndicadoresDisponiveis = await _indicadorService.GetAtivosAsync();
        ViewBag.GruposIndicadores = await _inqueritoService.GetGruposIndicadoresAsync(id);

        return View(inquerito);
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarIndicador(int inqueritoId, int indicadorId)
    {
        try
        {
            await _inqueritoService.AdicionarIndicadorAsync(inqueritoId, indicadorId);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoverIndicador(int grupoId)
    {
        try
        {
            await _inqueritoService.RemoverIndicadorAsync(grupoId);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> ReordenarIndicadores([FromBody] ReordenarComPosicoesRequest request)
    {
        try
        {
            await _inqueritoService.ReordenarIndicadoresComPosicoesAsync(request.InqueritoId, request.Itens.ToDictionary(i => i.Id, i => i.Ordem));
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AtivarIndicadores(int inqueritoId, bool ativar)
    {
        try
        {
            await _inqueritoService.AtivarIndicadoresAsync(inqueritoId, ativar);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // GET: Inqueritos/Ordenar/5
    public async Task<IActionResult> Ordenar(int id)
    {
        var inquerito = await _inqueritoService.GetByIdWithDetailsAsync(id);
        if (inquerito == null)
            return NotFound();
        return View(inquerito);
    }

    // POST: Inqueritos/ReordenarQuestoes
    [HttpPost]
    public async Task<IActionResult> ReordenarQuestoes([FromBody] ReordenarComPosicoesRequest request)
    {
        try
        {
            await _inqueritoService.ReordenarQuestoesComPosicoesAsync(request.InqueritoId, request.Itens.ToDictionary(i => i.Id, i => i.Ordem));
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    public class ReordenarRequest
    {
        public int InqueritoId { get; set; }
        public List<int> NovaOrdem { get; set; } = new();
    }

    public class ReordenarComPosicoesRequest
    {
        public int InqueritoId { get; set; }
        public List<ItemOrdem> Itens { get; set; } = new();
    }

    public class ItemOrdem
    {
        public int Id { get; set; }
        public int Ordem { get; set; }
    }
}
