using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.DTOs.Usuario;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Enums;
using RntSurvey.Web.ViewModels;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

public class AccountController : Controller
{
    private readonly IActiveDirectoryService _adService;
    private readonly IUsuarioService _usuarioService;
    private readonly AuditService _auditService;

    public AccountController(IActiveDirectoryService adService, IUsuarioService usuarioService, AuditService auditService)
    {
        _adService = adService;
        _usuarioService = usuarioService;
        _auditService = auditService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        // Validar credenciais no AD
        if (!_adService.ValidateCredentials(model.Username, model.Password))
        {
            ModelState.AddModelError(string.Empty, "Credenciais inválidas");
            return View(model);
        }

        // Verificar se o utilizador existe no sistema
        var usuario = await _usuarioService.GetByUsernameAsync(model.Username);
        
        if (usuario == null)
        {
            // Primeiro login - criar utilizador a partir do AD
            var adUserInfo = _adService.GetUserInfo(model.Username);
            if (adUserInfo == null)
            {
                ModelState.AddModelError(string.Empty, "Não foi possível obter informações do utilizador");
                return View(model);
            }

            // Criar utilizador com role padrão (Gestor)
            var createDto = new UsuarioCreateDto
            {
                Username = adUserInfo.Username,
                Nome = adUserInfo.Nome,
                Email = adUserInfo.Email,
                Role = Role.Gestor
            };

            usuario = await _usuarioService.CreateAsync(createDto);
        }

        if (!usuario.Ativo)
        {
            ModelState.AddModelError(string.Empty, "Utilizador inativo");
            return View(model);
        }

        // Criar claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.GivenName, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Role.ToString()),
            new Claim("AreaId", usuario.AreaId?.ToString() ?? "")
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        // Registrar log de auditoria - Login
        await _auditService.RegistrarAsync(
            acao: AuditTipoAcao.Login,
            entidade: "Usuario",
            entidadeId: usuario.Id,
            descricao: $"Usuário '{usuario.Nome}' fez login com sucesso"
        );

        // Redirecionar baseado na role
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return usuario.Role == Role.Admin 
            ? RedirectToAction("Index", "Home") 
            : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // Registrar log de auditoria - Logout (antes de fazer logout)
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = User.FindFirstValue(ClaimTypes.Name);
        
        if (!string.IsNullOrEmpty(userId) && int.TryParse(userId, out var id))
        {
            await _auditService.RegistrarAsync(
                acao: AuditTipoAcao.Logout,
                entidade: "Usuario",
                entidadeId: id,
                descricao: $"Usuário '{userName}' fez logout"
            );
        }
        
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}

// Atributo para permitir anónimo
public class AllowAnonymousAttribute : Attribute { }
