using Kiosco;
using Microsoft.EntityFrameworkCore;

namespace ApiTurnos.Datos;

public class TurnosDbContext : DbContext
{
    public TurnosDbContext(DbContextOptions<TurnosDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Turno> Turnos => Set<Turno>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Turno>(turno =>
        {
            turno.HasKey(t => t.NumeroTurno);
            turno.Property(t => t.NumeroTurno).ValueGeneratedNever(); 
            turno.Property(t => t.Estado).HasConversion<string>().HasMaxLength(20);
        });
    }
}
