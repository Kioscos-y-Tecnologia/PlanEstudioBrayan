using Kiosco;
using ApiTurnos.Datos;
using Microsoft.EntityFrameworkCore;
using ApiTurnos.Errores;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ApiTurnos.Hubs;
using ApiTurnos.Cache;
using ApiTurnos.Colas;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<ManejadorGlobalDeErrores>();
builder.Services.AddSignalR();
builder.Services.AddScoped<CacheDeTurnos>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
  {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emisor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Clave"]!))
        };
               opciones.Events = new JwtBearerEvents
        {
   OnMessageReceived = contexto =>
{
    string? token = contexto.Request.Query["access_token"];   // ← blanco 1
    PathString ruta = contexto.HttpContext.Request.Path;

    if (!string.IsNullOrEmpty(token) && ruta.StartsWithSegments("/hubs/turnos"))  // ← blanco 2
    {
        contexto.Token = token;
    }

    return Task.CompletedTask;
    }
};
    }); 
builder.Services.AddScoped<ServicioDeTurnos>();
builder.Services.AddStackExchangeRedisCache (opciones =>
{
    opciones.Configuration = "localhost:6379";
});
builder.Services.AddAuthorization();
builder.Services.AddHostedService<TrabajadorDeAuditoria>();
builder.Services.AddSingleton<ColaDeTareas>();
builder.Services.AddDbContext<TurnosDbContext>(
    opciones => opciones.UseSqlServer(builder.Configuration.GetConnectionString("TurnosDb")));
builder.Services.AddScoped<IRepositorioTurnos, RepositorioEfCore>();
builder.Services.AddScoped<ServicioDeTurnos>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication(); 
app.UseAuthorization();
app.MapControllers();
app.MapHub<TurnosHub>("/hubs/turnos");
app.Run();