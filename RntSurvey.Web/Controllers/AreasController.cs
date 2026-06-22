using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Area;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Enums;

namespace RntSurvey.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AreasController : Controller
{
    private readonly IAreaService _areaService;
    private readonly AuditService _auditService;

    public AreasController(IAreaService areaService, AuditService auditService)
    {
        _areaService = areaService;
        _auditService = auditService;
    }

    public async Task<IActionResult> Index()
    {
        var areas = await _areaService.GetAllAsync();
        return View(areas);
    }

    public async Task<IActionResult> Details(int id)
    {
        var area = await _areaService.GetByIdAsync(id);
        if (area == null)
            return NotFound();
        return View(area);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AreaCreateDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var area = await _areaService.CreateAsync(dto);
            
            // Registrar log de auditoria
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Create,
                entidade: "Area",
                entidadeId: area.Id,
                descricao: $"Área '{dto.Nome}' criada"
            );
            
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var area = await _areaService.GetByIdAsync(id);
        if (area == null)
            return NotFound();

        var dto = new AreaUpdateDto
        {
            Id = area.Id,
            Nome = area.Nome,
            Codigo = area.Codigo,
            Descricao = area.Descricao,
            Ativa = area.Ativa,
            TotalColaboradores = area.TotalColaboradores
        };
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AreaUpdateDto dto)
    {
        if (id != dto.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            // Buscar dados antigos para auditoria
            var areaAntiga = await _areaService.GetByIdAsync(dto.Id);
            
            await _areaService.UpdateAsync(dto);
            
            // Registrar log de auditoria
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Update,
                entidade: "Area",
                entidadeId: dto.Id,
                descricao: $"Área '{dto.Nome}' atualizada",
                dadosAntigos: new { areaAntiga.Nome, areaAntiga.Codigo, areaAntiga.Ativa },
                dadosNovos: new { dto.Nome, dto.Codigo, dto.Ativa }
            );
            
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var area = await _areaService.GetByIdAsync(id);
        if (area == null)
            return NotFound();
        return View(area);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            // Buscar dados antigos para auditoria
            var area = await _areaService.GetByIdAsync(id);
            
            // Registrar log de auditoria antes de deletar
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Delete,
                entidade: "Area",
                entidadeId: id,
                descricao: $"Área '{area.Nome}' excluída",
                dadosAntigos: new { area.Nome, area.Codigo }
            );
            
            await _areaService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var area = await _areaService.GetByIdAsync(id);
            return View(area);
        }
    }
}
