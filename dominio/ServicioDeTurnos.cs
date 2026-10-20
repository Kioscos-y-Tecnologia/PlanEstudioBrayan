namespace Kiosco;

public class ServicioDeTurnos
{
    private readonly IRepositorioTurnos _repositorio;

      public ServicioDeTurnos(IRepositorioTurnos repositorio)
    {
        _repositorio = repositorio;
    }
    public Turno TomarTurno(int sedeId)
    {
        int siguiente = _repositorio.ObtenerTodos().Count + 1;   
        Turno turno = new Turno(siguiente, sedeId);
        _repositorio.Guardar(turno);
        return turno;
    }
    public void LlamarTurno(int numero)
    {
        Turno? turno = _repositorio.ObtenerPorNumero(numero);

        if (turno == null)
    throw new TurnoNoEncontradoException(numero);
        turno.Llamar();
        _repositorio.Guardar(turno);
        
    }
      public void CancelarTurno(int numero, string motivo)
    {
        Turno? turno = _repositorio.ObtenerPorNumero(numero);

        if (turno == null)
    throw new TurnoNoEncontradoException(numero);
        turno.Cancelar(motivo);
        _repositorio.Guardar(turno);
        
    }
         public void AtenderTurno(int numero)
    {
        Turno? turno = _repositorio.ObtenerPorNumero(numero);

        if (turno == null)
    throw new TurnoNoEncontradoException(numero);
        turno.Atender();
        _repositorio.Guardar(turno);
        
    }
      public List<Turno> ListarTurnos()
    {
        return _repositorio.ObtenerTodos();
    }
}