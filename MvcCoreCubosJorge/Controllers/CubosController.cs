using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCoreCubosJorge.Extensions;
using MvcCoreCubosJorge.Filters;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Repositories;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Controllers
{
    public class CubosController : Controller
    {
        private CubosRepository repo;
        private IMemoryCache memoryCache;

        public CubosController(CubosRepository repo, IMemoryCache memoryCache)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index(int? idCubo, int? idFavorito)
        {
            //CARRITO
            if(idCubo != null)
            {
                List<int> idsCubos;
                if (HttpContext.Session.GetObject<List<int>>("IDSCUBOS") != null)
                {
                    idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                }
                else
                {
                    idsCubos = new List<int>();
                }
                idsCubos.Add(idCubo.Value);
                HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                ViewData["MENSAJE"] = "Cubos en el carrito: " + idsCubos.Count;
            }

            //FAVORITOS
            if (idFavorito != null)
            {
                List<Cubo> cubosFavoritos;
                if (this.memoryCache.Get<List<Cubo>>("FAVORITOS") == null)
                {
                    cubosFavoritos = new List<Cubo>();
                }
                else
                {
                    cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                }
                Cubo cuboFavorito = await this.repo.FindCuboByIdAsync(idFavorito.Value);
                cubosFavoritos.Add(cuboFavorito);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }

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

        [AuthorizeUsers(Policy = "USUARIO")]
        public async Task<IActionResult> Carrito(int? idEliminar)
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "No existen cubos en el carrito";
                return View();
            }
            else
            {
                if (idEliminar != null)
                {
                    idsCubos.Remove(idEliminar.Value);
                    if (idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                    }
                    else
                    {
                        HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                    }
                }
                List<Cubo> cubosCarrito = await this.repo.GetCubosCarrito(idsCubos);
                return View(cubosCarrito);
            }
        }

        [AuthorizeUsers(Policy = "USUARIO")]
        public async Task<IActionResult> CubosFavoritos(int? idEliminar)
        {
            if (this.memoryCache.Get<List<Cubo>>("FAVORITOS") == null)
            {
                ViewData["MENSAJE"] = "No tienes cubos favoritos";
                return View();
            }
            else
            {
                List<Cubo> cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                if (idEliminar != null)
                {  
                    Cubo delete = cubosFavoritos.Find(c => c.IdCubo == idEliminar.Value);
                    cubosFavoritos.Remove(delete);
                    if (cubosFavoritos.Count == 0)
                    {
                        this.memoryCache.Remove("FAVORITOS");
                    }
                    else
                    {
                        this.memoryCache.Set("FAVORITOS", cubosFavoritos);
                    }
                }
                cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                return View(cubosFavoritos);
            }
        }

        [AuthorizeUsers(Policy = "USUARIO")]
        public async Task<IActionResult> ProcesarCompra()
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");

            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "Debe haber productos en el carrito";
                return View();
            }

            string idUsuarioString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int idUsuario = int.Parse(idUsuarioString);

            await this.repo.RealizarPedidoAsync(idsCubos, idUsuario);

            HttpContext.Session.Remove("IDSCUBOS");

            ViewData["MENSAJE"] = "¡Compra realizada con éxito!";
            return View("PedidoCompletado");

        }

        public IActionResult PedidoCompletado()
        {
            return View();
        }

    }
}
