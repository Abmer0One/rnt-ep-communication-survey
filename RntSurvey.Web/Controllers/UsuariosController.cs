using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Area;
using RntSurvey.Application.DTOs.Usuario;
using RntSurvey.Application.Interfaces;
using RntSurvey.Domain.Enums;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

[Authorize]
public class UsuariosController : Controller
{
    private readonly IUsuarioService _usuarioService;
    private readonly IAreaService _areaService;
    private readonly IActiveDirectoryService _adService;

    public UsuariosController(
        IUsuarioService usuarioService,
        IAreaService areaService,
        IActiveDirectoryService adService)
    {
        _usuarioService = usuarioService;
        _areaService = areaService;
        _adService = adService;
    }

    // GET: Usuarios
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarioService.GetAllAsync();
        return View(usuarios);
    }

    // GET: Usuarios/Details/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var usuario = await _usuarioService.GetByIdAsync(id.Value);
        if (usuario == null)
            return NotFound();

        return View(usuario);
    }

    // GET: Usuarios/Create
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create()
    {
        await LoadViewBagData();
        return View();
    }

    // POST: Usuarios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(UsuarioCreateDto dto)
    {
        if (ModelState.IsValid)
        {
            // Verificar se o utilizador já existe
            if (await _usuarioService.UsuarioExisteAsync(dto.Username))
            {
                ModelState.AddModelError("Username", "Este nome de utilizador já existe.");
                await LoadViewBagData();
                return View(dto);
            }

            await _usuarioService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        await LoadViewBagData();
        return View(dto);
    }

    // GET: Usuarios/Edit/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var usuario = await _usuarioService.GetByIdAsync(id.Value);
        if (usuario == null)
            return NotFound();

        var dto = new UsuarioCreateDto
        {
            Username = usuario.Username,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Role = usuario.Role,
            AreaId = usuario.AreaId,
            Ativo = usuario.Ativo
        };

        await LoadViewBagData();
        return View(dto);
    }

    // POST: Usuarios/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id, UsuarioCreateDto dto)
    {
        if (ModelState.IsValid)
        {
            await _usuarioService.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        await LoadViewBagData();
        return View(dto);
    }

    // GET: Usuarios/Delete/5
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var usuario = await _usuarioService.GetByIdAsync(id.Value);
        if (usuario == null)
            return NotFound();

        return View(usuario);
    }

    // POST: Usuarios/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _usuarioService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // GET: Usuarios/SearchAd
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult SearchAd(string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 3)
            return Json(new List<AdUserInfoDto>());

        var users = _adService.SearchUsers(term);
        return Json(users);
    }

    private async Task LoadViewBagData()
    {
        var areas = await _areaService.GetAllAsync();
        ViewBag.Areas = areas;
        ViewBag.Roles = Enum.GetValues<Role>()
            .Select(r => new { Value = (int)r, Text = r.ToString() })
            .ToList();
    }
}
