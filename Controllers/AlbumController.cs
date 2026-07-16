using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP04.Models;

namespace TP04.Controllers;

public class AlbumController : Controller
{
    private readonly ILogger<AlbumController> _logger;

    public AlbumController(ILogger<AlbumController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AbrirPaquete()
{
    Paquetes paquete = new Paquetes();
    List<Jugadores> figuritas = paquete.getPaquete();
    DB bd = new DB();

    foreach (Jugadores jugador in figuritas)
    {
        bd.ActualizarFigurita(jugador.idJugadores);
    }

    ViewBag.paquete = figuritas;

    return View("AbrirPaquete");
}
      

    
    public IActionResult VerTodasFiguritas(){
        DB bd = new DB();
        ViewBag.figuritasTodas=bd.GetJugadores();
        int i = 0;
        foreach (Jugadores jugador in ViewBag.figuritasTodas)
        {
            ViewBag.cantFiguritas[i] = bd.GetCantidadFiguritas(i);
            i++;
        }
        return View("VerAlbum");
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult VerAlbum()
    {
        DB bd = new DB();
        ViewBag.figuritasTodas = bd.GetJugadores();

        return View();
    }
}
