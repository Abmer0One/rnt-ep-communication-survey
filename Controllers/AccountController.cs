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
    
    public IActionResult Profile()
    {
        // Check if user is authenticated
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString))
        {
            return RedirectToAction("Login", "Account");
        }
        
        if (!int.TryParse(userIdString, out int userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }
        
        var viewModel = new RNT.Comunicacao.Models.ViewModels.UserProfileViewModel
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
        
        return View(viewModel);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
    {
        // Check if user is authenticated
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString))
        {
            return RedirectToAction("Login", "Account");
        }
        
        if (!int.TryParse(userIdString, out int userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }
        
        // Validate input
        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
        {
            TempData["ErrorMessage"] = "Por favor, preencha todos os campos.";
            return RedirectToAction("Profile");
        }
        
        // Check current password
        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
        {
            TempData["ErrorMessage"] = "A senha atual está incorreta.";
            return RedirectToAction("Profile");
        }
        
        // Check if new passwords match
        if (newPassword != confirmPassword)
        {
            TempData["ErrorMessage"] = "As novas senhas não coincidem.";
            return RedirectToAction("Profile");
        }
        
        // Check password length
        if (newPassword.Length < 6)
        {
            TempData["ErrorMessage"] = "A nova senha deve ter pelo menos 6 caracteres.";
            return RedirectToAction("Profile");
        }
        
        // Update password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        
        _context.SaveChanges();
        
        TempData["SuccessMessage"] = "Senha alterada com sucesso!";
        return RedirectToAction("Profile");
    }
}