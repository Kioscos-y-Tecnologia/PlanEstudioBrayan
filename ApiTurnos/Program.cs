using Kiosco;
using ApiTurnos.Datos;
using Microsoft.EntityFrameworkCore;
using ApiTurnos.Errores;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<ManejadorGlobalDeErrores>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<TurnosDbContext>(
    opciones => opciones.UseSqlite("Data Source=turnos.db"));
builder.Services.AddScoped<IRepositorioTurnos, RepositorioEfCore>();
builder.Services.AddScoped<ServicioDeTurnos>();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

