namespace Kiosco;

public class RepositorioEnMemoria : IRepositorioTurnos
{
private readonly List<Turno> _turnos = new();
    public void Guardar(Turno turno)
    {   Turno? existente = ObtenerPorNumero(turno.NumeroTurno);
         if (existente == null)
        _turnos.Add(turno);
    }
        public List<Turno> ObtenerTodos()
    {
        return _turnos;
    }
    public Turno? ObtenerPorNumero(int numeroTurno)
    {
        foreach (Turno turno in _turnos)
        {
            if (numeroTurno == turno.NumeroTurno)
                return turno;
        }

        return null;
    }

}