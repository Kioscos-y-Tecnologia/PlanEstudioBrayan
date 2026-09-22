

namespace Kiosco;
  
      public class Turno
{ 
    public int NumeroTurno {get;}
    
    public DateTime? HoraLlamado{get; private set;}

    public string? MotivoCancelacion{get;private set;}

    public Estados Estado {get; private set;}



  public Turno(int numeroTurno )
  { 

   if (numeroTurno <= 0)
   throw new ArgumentException ("el numero es menor o igual a 0 y debe ser mayor", nameof (numeroTurno));

    NumeroTurno = numeroTurno;

    Estado = Estados.TurnoTomado ;
        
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
