using Microsoft.AspNetCore.Mvc;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Controllers
{
    public class CubosController : Controller
    {
        private CubosRepository repo;

        public CubosController(CubosRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }

        public async Task<IActionResult> Details(int idCubo)
        {
            Cubo cubo = await this.repo.FindCuboByIdAsync(idCubo);
            return View(cubo);
        }

        public async Task<IActionResult> CubosMarca(int idMarca)
        {
            List<Cubo> cubos = await this.repo.GetCubosMarcaAsync(idMarca);
            return View(cubos);
        }
    }
}
