using Microsoft.EntityFrameworkCore;
using MvcCoreCubosJorge.Data;
using MvcCoreCubosJorge.Models;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Repositories
{
    public class CubosRepository
    {
        private CubosContext context;

        public CubosRepository(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }

        public async Task<Cubo> FindCuboByIdAsync(int idCubo)
        {
            return await this.context.Cubos
                .FirstOrDefaultAsync(c => c.IdCubo == idCubo);
        }

        public async Task<List<Marca>> GetMarcasAsync()
        {
            return await this.context.Marcas.ToListAsync();
        }

        public async Task<List<Cubo>> GetCubosMarcaAsync(int idMarca)
        {
            return await this.context.Cubos
                .Where(c => c.IdMarca == idMarca)
                .ToListAsync();
        }

    }
}
