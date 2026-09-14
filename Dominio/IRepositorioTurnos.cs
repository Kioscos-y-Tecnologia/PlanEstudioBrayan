namespace Kiosco;
public interface IRepositorioTurnos
{
    void Guardar(Turno turno);
    Turno? ObtenerPorNumero( int numeroTurno );
    List<Turno> ObtenerTodos();
}