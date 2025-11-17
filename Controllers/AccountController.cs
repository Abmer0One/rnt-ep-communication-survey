using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RNT.Comunicacao.Data;
using RNT.Comunicacao.Models;

namespace RNT.Comunicacao.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<AccountController> _logger;

    public AccountController(AppDbContext context, ILogger<AccountController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Por favor, preencha todos os campos.";
            return View();
        }

        var user = _context.Users
            .Where(u => u.Username == username && u.IsActive)
            .FirstOrDefault();

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            ViewBag.Error = "Nome de usuário ou senha inválidos.";
            return View();
        }

        // In a real application, you would sign in the user using ASP.NET Core Identity
        // For simplicity, we're just redirecting to the admin area
        HttpContext.Session.SetString("UserId", user.UserId.ToString());
        HttpContext.Session.SetString("UserRole", user.Role);

        return RedirectToAction("Dashboard", "Admin");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Public");
    }
}