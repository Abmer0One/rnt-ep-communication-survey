using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using RntSurvey.Application.Interfaces;
using RntSurvey.Application.Mappings;
using RntSurvey.Application.Services;
using RntSurvey.Domain.Interfaces;
using RntSurvey.Infrastructure.ActiveDirectory;
using RntSurvey.Infrastructure.Data;
using RntSurvey.Infrastructure.Repositories;
using System.Security.Claims;

// Configurar licença QuestPDF (Community)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), 
        sqlOptions => sqlOptions.CommandTimeout(120)));

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>(), typeof(MappingProfile).Assembly);

// Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IInqueritoService, InqueritoService>();
builder.Services.AddScoped<IQuestaoService, QuestaoService>();
builder.Services.AddScoped<IRespostaService, RespostaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IFichaFisicaService, FichaFisicaService>();
builder.Services.AddScoped<IIndicadorService, IndicadorService>();
builder.Services.AddScoped<IIndicadorResultadoService, IndicadorResultadoService>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<TokenAcessoPublicoService>();
builder.Services.AddScoped<AuditService>();

// Registrar IHttpContextAccessor para auditoria
builder.Services.AddHttpContextAccessor();

// Active Directory
var adServer = builder.Configuration["ActiveDirectory:Server"] ?? "rnt.local";
var adPort = builder.Configuration.GetValue<int>("ActiveDirectory:Port", 389);
var adDomain = builder.Configuration["ActiveDirectory:Domain"] ?? "RNT";
var adSearchBase = builder.Configuration["ActiveDirectory:SearchBase"] ?? "DC=rnt,DC=local";
var adUseSsl = builder.Configuration.GetValue<bool>("ActiveDirectory:UseSsl", false);
var adTimeout = builder.Configuration.GetValue<int>("ActiveDirectory:ConnectionTimeout", 30);

builder.Services.AddScoped<IActiveDirectoryService>(sp => 
    new ActiveDirectoryService(adServer, adPort, adDomain, adSearchBase, adUseSsl, adTimeout));

// Authentication & Authorization
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => 
        policy.RequireClaim(ClaimTypes.Role, "Admin"));
    options.AddPolicy("GestorOnly", policy => 
        policy.RequireClaim(ClaimTypes.Role, "Gestor"));
    options.AddPolicy("AdminOrGestor", policy => 
        policy.RequireClaim(ClaimTypes.Role, "Admin", "Gestor"));
});

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "publico",
    pattern: "survey/{token}",
    defaults: new { controller = "Publico", action = "BoasVindas" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

app.Run();
