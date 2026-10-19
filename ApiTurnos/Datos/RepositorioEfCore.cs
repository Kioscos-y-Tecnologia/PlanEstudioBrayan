using Kiosco;
using Microsoft.EntityFrameworkCore;

namespace ApiTurnos.Datos;

public class RepositorioEfCore : IRepositorioTurnos
{
    private readonly TurnosDbContext _contexto;

    public RepositorioEfCore(TurnosDbContext contexto)
    {
        _contexto = contexto;
    }

    public void Guardar(Turno turno)
    {
        Turno? existente = _contexto.Turnos.Find(turno.NumeroTurno);

         if (existente == null)
             _contexto.Turnos.Add(turno);

        _contexto.SaveChanges();
    }
 
    public Turno? ObtenerPorNumero(int numeroTurno)
    {
        return _contexto.Turnos.Find(numeroTurno);
    }

    public List<Turno> ObtenerTodos()
    {
       
        return _contexto.Turnos.AsNoTracking().ToList();
        
    }

} 
