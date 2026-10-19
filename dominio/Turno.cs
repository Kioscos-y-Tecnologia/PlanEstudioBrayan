namespace Kiosco; //name espace es para crear un conjunto se puede ver como una casa con sus habitaciones 
  
      public class Turno //esto es decir que hay una clase que es publica llamda turno 
{ 
    public int NumeroTurno {get;} //un numero que se puede leer pero no modificar
    
    public DateTime? HoraLlamado{get; private set;} //una fecha que tiene hora se puede leer y agregar

    public string? MotivoCancelacion{get;private set;} // texto se puede leer y agregar

    public Estados Estado {get; private set;} 



  public Turno(int numeroTurno ) 
  { 

   if (numeroTurno <= 0)
   throw new ArgumentException ("el numero es menor o igual a 0 y debe ser mayor", nameof (numeroTurno)); //nameof si se hacen cambios de parametro 1 se identifique en ccaso que no deje copilar facilmente y 2 visual lo modifica autormaticamente 

    NumeroTurno = numeroTurno;

    Estado = Estados.TurnoTomado ;  //en caso que no se cumpla la condicion pasa a estar en numero tomado
        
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
