namespace Kiosco; //name espace es para crear un conjunto se puede ver como una casa con sus habitaciones 
  
      public class Turno //esto es decir que hay una clase que es publica llamda turno 
{ 
    public int NumeroTurno {get;} //un numero que se puede leer pero no modificar
    
    public DateTime? HoraLlamado{get; private set;} //una fecha que tiene hora se puede leer y agregar

    public string? MotivoCancelacion{get;private set;} // texto se puede leer y agregar

    public Estados Estado {get; private set;} 

    public int SedeId {get;}

public Turno(int numeroTurno, int sedeId)
{
    if (numeroTurno <= 0)
        throw new ArgumentException("el numero es menor o igual a 0 y debe ser mayor", nameof(numeroTurno));

    if (sedeId <= 0)
        throw new ArgumentException("la sede no es valida", nameof(sedeId));

    NumeroTurno = numeroTurno;
    SedeId = sedeId;
    Estado = Estados.TurnoTomado;
}

  public void Llamar()
 { 
  if (Estado == Estados.Cancelado || Estado == Estados.Despachado)
  throw  new InvalidOperationException ("el turno fue Despachado o cancelado.");

  Estado = Estados.Proceso;
  HoraLlamado = DateTime.Now;
 
 }
public void  Atender()
 { 
  if (Estado != Estados.Proceso)
  throw new InvalidOperationException ("su turno ha sido tomado.");
 Estado = Estados.Despachado;

 }

 public void Cancelar(string motivo )
  {
    if (Estado == Estados.Cancelado || Estado == Estados.Despachado)
     throw new InvalidOperationException("su turno fue cancelado o despachado");
     Estado = Estados.Cancelado ;
     MotivoCancelacion =motivo;
  }
}
