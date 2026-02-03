using Microsoft.AspNetCore.Mvc;
using PracticaFinal1.Models;
using PracticaFinal1.Repositories;

namespace PracticaFinal1.Controllers
{
    public class UsuariosController : Controller
    {
        private RepositoryUsuarios repo;

        public UsuariosController()
        {
            this.repo = new RepositoryUsuarios();
        }

        public IActionResult Index()
        {
            List<Alumno> alumnos = repo.GetAlumnos();
            return View(alumnos);
        }

        public IActionResult Details(int idusuario)
        {
            List<Datos> datos = repo.GetDatos(idusuario);
            Alumno alumno = repo.FindAlumno(idusuario);
            ViewData["Alumno"] = alumno;
            return View(datos);
        }
    }
}
