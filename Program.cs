using Microsoft.EntityFrameworkCore;
using RNT.Comunicacao.Data;
using RNT.Comunicacao.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register our services
builder.Services.AddScoped<AuthService>(provider =>
    new AuthService(
        builder.Configuration["Jwt:Key"] ?? "ChaveSecretaComMaisDe32Caracteres",
        builder.Configuration["Jwt:Issuer"] ?? "RNT.Comunicacao",
        builder.Configuration["Jwt:Audience"] ?? "RNT.ComunicacaoUsers",
        int.Parse(builder.Configuration["Jwt:ExpireHours"] ?? "24")));
builder.Services.AddScoped<ExportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Public}/{action=Index}/{id?}")
    .WithStaticAssets();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.SeedDatabaseAsync(context).Wait();
}

app.Run();
