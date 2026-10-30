using Kiosco;
using Microsoft.EntityFrameworkCore;

namespace ApiTurnos.Datos;

public class TurnosDbContext : DbContext
{
    public TurnosDbContext(DbContextOptions<TurnosDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Sede> Sedes  => Set<Sede>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sede>(sede =>
{
    sede.HasKey(s => s.Id);
    sede.Property(s => s.Nombre).HasMaxLength(100).IsRequired();

});

        modelBuilder.Entity<Turno>(turno =>
        {
            turno.HasKey(t => t.NumeroTurno);
            turno.Property(t => t.NumeroTurno).ValueGeneratedNever(); 
            turno.Property(t => t.Estado).HasConversion<string>().HasMaxLength(20);
            turno.Property(t => t.MotivoCancelacion).HasMaxLength(200);
                turno.HasOne<Sede>()
     .WithMany()
     .HasForeignKey(t => t.SedeId)
     .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
