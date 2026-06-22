using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RntSurvey.Application.Interfaces;
using System.Security.Claims;

namespace RntSurvey.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IDashboardService dashboardService, ILogger<HomeController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var areaId = User.FindFirstValue("AreaId");
        int? areaIdFilter = string.IsNullOrEmpty(areaId) ? null : int.Parse(areaId);
        
        // Se for Admin, não filtra por área
        if (User.IsInRole("Admin"))
            areaIdFilter = null;

        var dashboard = await _dashboardService.GetDashboardAsync(areaIdFilter);
        var inqueritos = await _dashboardService.GetInqueritosResumoAsync(areaIdFilter);

        ViewBag.Dashboard = dashboard;
        ViewBag.Inqueritos = inqueritos;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
