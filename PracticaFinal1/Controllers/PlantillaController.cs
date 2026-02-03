using Microsoft.AspNetCore.Mvc;
using PracticaFinal1.Models;
using PracticaFinal1.Repositories;

namespace PracticaFinal1.Controllers
{
    public class PlantillaController : Controller
    {
        RepositoryPlantilla repo;

        public PlantillaController()
        {
            repo = new RepositoryPlantilla();
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Plantilla> plantillas = repo.GetPlantillas();
            return View(plantillas);
        }

        public IActionResult UpsertPlantilla()
        {
            return View();
        }

        public IActionResult BusquedaPlantilla()
        {
            List<string> funciones = repo.GetFunciones();
            ViewData["Funciones"] = funciones;
            return View();
        }

        [HttpPost]
        public IActionResult UpsertPlantilla(Plantilla plantilla)
        {
            int registros = repo.UpsertPlantilla(plantilla.HospitalCod, plantilla.SalaCod, plantilla.EmpleadoNo, plantilla.Apellido, plantilla.Funcion, plantilla.Turno, plantilla.Salario);
            ViewData["Mensaje"] = "Se ha modificado " + registros + " registro/s";
            return View();
        }

        [HttpPost]
        public IActionResult BusquedaPlantilla(string funcion)
        {
            List<string> funciones = repo.GetFunciones();
            ViewData["Funciones"] = funciones;
            Resume resume = repo.GetResume(funcion);
            return View(resume);
        }
    }
}
