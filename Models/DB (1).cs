namespace TP04.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using TP04.Models;
public class DB
{
    string _connectionString = @"Server=localhost;DataBase=BD_TP04;Integrated Security=True;TrustServerCertificate=True;";
    public List<Jugadores> GetJugadores()
    {
        List<Jugadores> jugadores = new List<Jugadores>();
        using (SqlConnection conexion = new SqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Jugadores ORDER BY idSelecciones, numeroCamiseta";
            jugadores = conexion.Query<Jugadores>(query).ToList();
        }
        return jugadores;
    }

    public List<Jugadores> GetFiguritasNoPegadas()
    {
        List<Jugadores> figuritasNoPegadas = new List<Jugadores>();
        using (SqlConnection conexion = new SqlConnection(_connectionString))
        {
            string query = "SELECT Jugadores.* FROM Jugadores INNER JOIN Figuritas ON Jugadores.idJugadores = Figuritas.idJugadores WHERE Figuritas.pegada = 0 OR Figuritas.pegada IS NULL ORDER BY Jugadores.numeroCamiseta";
            figuritasNoPegadas = conexion.Query<Jugadores>(query).ToList();
        }
        return figuritasNoPegadas;
    }
    
   
    public void ActualizarFigurita(int idJugadores)
    {
        using (SqlConnection conexion = new SqlConnection(_connectionString))
        {
            string query = @"UPDATE Figuritas SET cantidad = cantidad + 1 WHERE idJugadores = @idJugadores";
            conexion.Execute(query, new { idJugadores });
        }
    }

    public int GetCantidadFiguritasRepetidas (int idJugador)
    {
        using (SqlConnection conexion = new SqlConnection(_connectionString))
        {
            string query = "SELECT COUNT(*) FROM Figuritas WHERE idJugadores = @idJugador";
            int cantidadRepetidas = conexion.ExecuteScalar<int>(query, new { idJugador });
            return cantidadRepetidas;
        }
    }      
}