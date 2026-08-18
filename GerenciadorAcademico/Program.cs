using GerenciadorAcademico.Services;
using GerenciadorAcademico_.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// ... código anterior ...
builder.Services.AddControllersWithViews();

// Registrando nosso serviço como Singleton (uma única instância para toda a aplicação)
builder.Services.AddSingleton<IProjetoService, ProjetoService>();


// ... resto do código ...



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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Projetos}/{action=Index}/{id?}");

app.Run();
