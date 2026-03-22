using Microsoft.AspNetCore.Mvc;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Repositories;

namespace MvcCoreCubosJorge.ViewComponents
{
    public class MenuMarcasViewComponent: ViewComponent
    {
        private CubosRepository repo;

        public MenuMarcasViewComponent(CubosRepository repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Marca> marcas = await this.repo.GetMarcasAsync();
            return View(marcas);
        }

    }
}
