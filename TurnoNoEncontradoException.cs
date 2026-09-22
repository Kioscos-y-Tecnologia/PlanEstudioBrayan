namespace Kiosco;

public class TurnoNoEncontradoException : Exception
{
    public TurnoNoEncontradoException(int numeroTurno)
        : base($"No existe un turno con el numero {numeroTurno}.")
    {
    }
}