namespace TP04.Models;
public class Jugadores
{
    public int idJugadores {get; set;}
    public int idSelecciones {get; set;}
    public string nombre {get; set;}
    public string posicion {get; set;}
    public int numeroCamiseta {get; set;}
    public bool obtenida {get; set;}
    public string foto {get; set;}
    public Jugadores(){}
}