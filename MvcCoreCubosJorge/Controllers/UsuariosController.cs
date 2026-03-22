using Microsoft.AspNetCore.Mvc;
using MvcCoreCubosJorge.Filters;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Repositories;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Controllers
{
    public class UsuariosController : Controller
    {
        private UsuariosRepository repo;

        public UsuariosController(UsuariosRepository repo)
        {
            this.repo = repo;
        }

        [AuthorizeUsers]
        public async Task<IActionResult> Perfil()
        {
            string idUsuarioString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int idUsuario = int.Parse(idUsuarioString);
            Usuario user = await this.repo.GetUsuarioAsync(idUsuario);
            return View(user);
        }
    }
}
