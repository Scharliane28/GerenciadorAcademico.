using GerenciadorAcademicoApi.Data;

using GerenciadorAcademicoApi.Repositories;
using GerenciadorAcademicoApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration
    .GetConnectionString("AcademicoConnection")
    ?? throw new InvalidOperationException(
        "A conexão AcademicoConnection não foi configurada.");

builder.Services.AddDbContext<AcademicoDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<JsonFileStore>();

builder.Services.AddScoped<
    IProjetoRepository,
    ProjetoEfRepository>();

builder.Services.AddScoped<
    IProfessorRepository,
    ProfessorEfRepository>();

builder.Services.AddScoped<
    IProjetoService,
    ProjetoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Projetos}/{action=Index}/{id?}");

app.Run();