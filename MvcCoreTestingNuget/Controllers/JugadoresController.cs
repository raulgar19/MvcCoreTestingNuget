using JugadoresNugetRGM.Models;
using JugadoresNugetRGM.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MvcCoreTestingNuget.Controllers
{
    public class JugadoresController : Controller
    {
        private RepositoryJugadores repo;

        public JugadoresController(RepositoryJugadores repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<Jugador> jugadores = this.repo.GetJugadores();

            return View(jugadores);
        }
    }
}
