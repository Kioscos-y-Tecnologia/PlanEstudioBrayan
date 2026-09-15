using Kiosco;
using ApiTurnos.Datos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<TurnosDbContext>(
    opciones => opciones.UseSqlite("Data Source=turnos.db"));
builder.Services.AddScoped<IRepositorioTurnos, RepositorioEfCore>();
builder.Services.AddScoped<ServicioDeTurnos>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

