namespace TP04.Models;
public class Paquetes
{
    public List<Jugadores> getPaquete()
    {
        List<Jugadores> paquete = new List<Jugadores>();
        List<Jugadores> figuritas = new List<Jugadores>();
        DB bd= new DB();
        figuritas = bd.GetJugadores();
        for (int i = 1; i <= 5; i++) {
            Random random = new Random();
            int numeroAleatorio = random.Next(0, figuritas.Count());
            paquete.Add(figuritas[numeroAleatorio]);
            bd.ActualizarFigurita(figuritas[numeroAleatorio].idJugadores, true);
        }
        return paquete;
    }
}