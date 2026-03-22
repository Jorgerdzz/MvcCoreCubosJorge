using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Repositories;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Controllers
{
    public class ManagedController : Controller
    {
        private CubosRepository repo;
        private UsuariosRepository repoUsuarios;

        public ManagedController(CubosRepository repo, UsuariosRepository repoUsuarios)
        {
            this.repo = repo;
            this.repoUsuarios = repoUsuarios;
        }

        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogIn(string email, string password)
        {
            Usuario user = await this.repoUsuarios.LogInUserAsync(email, password);
            if(user != null)
            {
                ClaimsIdentity identity =
                    new ClaimsIdentity(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        ClaimTypes.Name, ClaimTypes.Role
                        );
                Claim claimName = new Claim(ClaimTypes.Name, user.Nombre);
                identity.AddClaim(claimName);

                Claim claimId = new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString());
                identity.AddClaim(claimId);

                Claim claimRol = new Claim(ClaimTypes.Role, user.Rol);
                identity.AddClaim(claimRol);

                Claim claimEmail = new Claim(ClaimTypes.Email, user.Email);
                identity.AddClaim(claimEmail);

                ClaimsPrincipal userPrincipal =
                    new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, userPrincipal);

                string controller =
                    TempData["controller"].ToString();

                string action =
                    TempData["action"].ToString();

                if (TempData["idCubo"] != null)
                {
                    string id = TempData["idCubo"].ToString();
                    return RedirectToAction(action, controller, new { id = id });
                }
                else
                {
                    return RedirectToAction(action, controller);
                }
            }
            else
            {
                ViewData["MENSAJE"] = "Credenciales incorrectas";
                return View();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string nombre, string email, string password, string rol, string imagenPerfil)
        {
            bool registrado = await this.repoUsuarios.RegisterUserAsync(nombre, email, password, rol, imagenPerfil);
            if (registrado)
            {
                ViewData["MENSAJE"] = "Registrado correctamente";
                return RedirectToAction("LogIn");
            }
            else
            {
                ViewData["MENSAJE"] = "No se ha registado correctamente";
                return View();
            }
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> AccessDenied()
        {
            return View();
        }
    }
}
