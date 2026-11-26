
using System.Text.Json.Serialization;
using GerenciadorAcademicoApi.Data;
using GerenciadorAcademicoApi.Repositories;
using GerenciadorAcademicoApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var conectiomString = builder.Configuration.
    GetConnectionString("AcademicoConnection") ?? throw new InvalidOperationException("A conexão AcademicoConnection não foi configurada");
builder.Services.AddDbContext<AcademicoDbContext>(option => option.UseSqlServer(conectiomString));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registros dos serviços e repositórios
builder.Services.AddScoped<IProjetoRepository, ProjetoEfRepository>();
builder.Services.AddScoped<IProfessorRepository, ProfessorEfRepository>();
builder.Services.AddScoped<IProjetoService, ProjetoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
