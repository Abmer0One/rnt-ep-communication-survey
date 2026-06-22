using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Questao;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Enums;

namespace RntSurvey.Web.Controllers;

[Authorize]
public class QuestoesController : Controller
{
    private readonly IQuestaoService _questaoService;
    private readonly IInqueritoService _inqueritoService;
    private readonly ILogger<QuestoesController> _logger;
    private readonly AuditService _auditService;

    public QuestoesController(IQuestaoService questaoService, IInqueritoService inqueritoService, ILogger<QuestoesController> logger, AuditService auditService)
    {
        _questaoService = questaoService;
        _inqueritoService = inqueritoService;
        _logger = logger;
        _auditService = auditService;
    }

    // GET: Questoes/Create/5 (inqueritoId)
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Create(int? id)
    {
        if (id == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdAsync(id.Value);
        if (inquerito == null)
            return NotFound();

        ViewBag.Inquerito = inquerito;
        ViewBag.TiposPergunta = Enum.GetValues<TipoPergunta>()
            .Select(t => new { Value = (int)t, Text = t.ToString() })
            .ToList();

        // Se o inquérito usa indicadores, carregar os grupos
        if (inquerito.TemIndicadores)
        {
            var grupos = await _inqueritoService.GetGruposIndicadoresAsync(id.Value);
            ViewBag.GruposIndicadores = grupos;
        }

        var dto = new QuestaoCreateDto
        {
            InqueritoId = id.Value,
            Obrigatoria = true
        };

        return View(dto);
    }

    // POST: Questoes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Create(QuestaoCreateDto dto)
    {
        _logger.LogInformation("=== POST Create Questao ===");
        _logger.LogInformation("InqueritoId: {InqueritoId}", dto.InqueritoId);
        _logger.LogInformation("Texto: {Texto}", dto.Texto);
        _logger.LogInformation("TipoPergunta: {TipoPergunta}", dto.TipoPergunta);
        _logger.LogInformation("Obrigatoria: {Obrigatoria}", dto.Obrigatoria);
        _logger.LogInformation("TipoGrafico: {TipoGrafico}", dto.TipoGrafico);
        _logger.LogInformation("OpcoesResposta Count: {Count}", dto.OpcoesResposta?.Count ?? 0);
        
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("ModelState inválido!");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                _logger.LogWarning("Erro: {Error}", error.ErrorMessage);
            }
        }
        
        if (ModelState.IsValid)
        {
            try
            {
                _logger.LogInformation("Criando questão...");
                var questao = await _questaoService.CreateAsync(dto);
                _logger.LogInformation("Questão criada com sucesso!");
                
                // Registrar log de auditoria
                await _auditService.RegistrarAsync(
                    acao: AuditTipoAcao.Create,
                    entidade: "Questao",
                    entidadeId: questao.Id,
                    descricao: $"Questão '{dto.Texto}' criada no inquérito ID {dto.InqueritoId}"
                );
                
                return RedirectToAction("Details", "Inqueritos", new { id = dto.InqueritoId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar questão");
                ModelState.AddModelError("", "Erro ao criar questão: " + ex.Message);
            }
        }

        var inquerito = await _inqueritoService.GetByIdAsync(dto.InqueritoId);
        ViewBag.Inquerito = inquerito;
        ViewBag.TiposPergunta = Enum.GetValues<TipoPergunta>()
            .Select(t => new { Value = (int)t, Text = t.ToString() })
            .ToList();

        return View(dto);
    }

    // GET: Questoes/Edit/5
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var questao = await _questaoService.GetByIdAsync(id.Value);
        if (questao == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdAsync(questao.InqueritoId);
        ViewBag.Inquerito = inquerito;
        ViewBag.TiposPergunta = Enum.GetValues<TipoPergunta>()
            .Select(t => new { Value = (int)t, Text = t.ToString() })
            .ToList();

        // Se o inquérito usa indicadores, carregar os grupos
        if (inquerito.TemIndicadores)
        {
            var grupos = await _inqueritoService.GetGruposIndicadoresAsync(questao.InqueritoId);
            ViewBag.GruposIndicadores = grupos;
        }

        var dto = new QuestaoCreateDto
        {
            InqueritoId = questao.InqueritoId,
            GrupoQuestoesId = questao.GrupoQuestoesId,
            Texto = questao.Texto,
            TipoPergunta = questao.TipoPergunta,
            Obrigatoria = questao.Obrigatoria,
            OpcoesResposta = questao.OpcoesResposta.Select(o => new OpcaoRespostaCreateDto
            {
                Texto = o.Texto,
                ValorNumerico = o.ValorNumerico
            }).ToList()
        };

        return View(dto);
    }

    // POST: Questoes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Edit(int id, QuestaoCreateDto dto)
    {
        if (ModelState.IsValid)
        {
            // Buscar dados antigos para auditoria
            var questaoAntiga = await _questaoService.GetByIdAsync(id);
            
            await _questaoService.UpdateAsync(id, dto);
            
            // Registrar log de auditoria
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Update,
                entidade: "Questao",
                entidadeId: id,
                descricao: $"Questão '{dto.Texto}' atualizada",
                dadosAntigos: new { questaoAntiga.Texto, questaoAntiga.TipoPergunta, questaoAntiga.Obrigatoria },
                dadosNovos: new { dto.Texto, dto.TipoPergunta, dto.Obrigatoria }
            );
            
            return RedirectToAction("Details", "Inqueritos", new { id = dto.InqueritoId });
        }

        var inquerito = await _inqueritoService.GetByIdAsync(dto.InqueritoId);
        ViewBag.Inquerito = inquerito;
        ViewBag.TiposPergunta = Enum.GetValues<TipoPergunta>()
            .Select(t => new { Value = (int)t, Text = t.ToString() })
            .ToList();

        return View(dto);
    }

    // GET: Questoes/Delete/5
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var questao = await _questaoService.GetByIdAsync(id.Value);
        if (questao == null)
            return NotFound();

        var inquerito = await _inqueritoService.GetByIdAsync(questao.InqueritoId);
        ViewBag.Inquerito = inquerito;

        return View(questao);
    }

    // POST: Questoes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var questao = await _questaoService.GetByIdAsync(id);
        if (questao == null)
            return NotFound();

        var inqueritoId = questao.InqueritoId;
        
        // Registrar log de auditoria antes de deletar
        await _auditService.RegistrarAsync(
            acao: AuditTipoAcao.Delete,
            entidade: "Questao",
            entidadeId: id,
            descricao: $"Questão '{questao.Texto}' excluída",
            dadosAntigos: new { questao.Texto, questao.TipoPergunta }
        );
        
        await _questaoService.DeleteAsync(id);
        return RedirectToAction("Details", "Inqueritos", new { id = inqueritoId });
    }

    // POST: Questoes/Reordenar
    [HttpPost]
    [Authorize(Policy = "AdminOrGestor")]
    public async Task<IActionResult> Reordenar(int inqueritoId, int questaoId, int novaOrdem)
    {
        await _questaoService.ReordenarAsync(inqueritoId, questaoId, novaOrdem);
        return Json(new { success = true });
    }
}
