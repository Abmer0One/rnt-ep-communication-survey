using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Indicador;
using RntSurvey.Application.Interfaces;

namespace RntSurvey.Web.Controllers;

[Authorize(Roles = "Admin,Gestor")]
public class IndicadoresController : Controller
{
    private readonly IIndicadorService _indicadorService;

    public IndicadoresController(IIndicadorService indicadorService)
    {
        _indicadorService = indicadorService;
    }

    public async Task<IActionResult> Index()
    {
        var indicadores = await _indicadorService.GetAllAsync();
        return View(indicadores);
    }

    public async Task<IActionResult> Details(int id)
    {
        var indicador = await _indicadorService.GetByIdAsync(id);
        if (indicador == null)
            return NotFound();
        return View(indicador);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IndicadorCreateDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _indicadorService.CreateAsync(dto);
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
        var indicador = await _indicadorService.GetByIdAsync(id);
        if (indicador == null)
            return NotFound();

        var dto = new IndicadorUpdateDto
        {
            Id = indicador.Id,
            Nome = indicador.Nome,
            Descricao = indicador.Descricao,
            FormulaCalculo = indicador.FormulaCalculo,
            Ativo = indicador.Ativo,
            TipoGrafico = indicador.TipoGrafico,
            CorPrimaria = indicador.CorPrimaria,
            CorSecundaria = indicador.CorSecundaria
        };

        ViewBag.TiposGrafico = Enum.GetValues<RntSurvey.Domain.Enums.TipoGrafico>()
            .Select(t => new { Value = (int)t, Text = t.ToString() })
            .ToList();

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IndicadorUpdateDto dto)
    {
        if (id != dto.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _indicadorService.UpdateAsync(id, dto);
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
        var indicador = await _indicadorService.GetByIdAsync(id);
        if (indicador == null)
            return NotFound();
        return View(indicador);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _indicadorService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> AtivarDesativar(int id)
    {
        try
        {
            await _indicadorService.AtivarDesativarAsync(id);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}
