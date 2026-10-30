namespace Kiosco;

public class Sede
{
    public int Id {get; private set; } 
    public string Nombre {get; private set;}

    public Sede (string nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        throw new ArgumentException("la sede debe tener nombre", nameof(nombre));
        Nombre = nombre;
    }
}