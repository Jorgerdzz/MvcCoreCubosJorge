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

        public async Task<List<Cubo>> GetCubosCarrito(List<int> idsCubos)
        {
            return await this.context.Cubos
                .Where(c => idsCubos.Contains(c.IdCubo))
                .ToListAsync();
        }

        public async Task<List<Cubo>> GetCubosNoCarrito(List<int> idsCubos)
        {
            return await this.context.Cubos
                .Where(c => !idsCubos.Contains(c.IdCubo))
                .ToListAsync();
        }

        public async Task RealizarPedidoAsync(List<int> idsCubos, int idUsuario)
        {
            // 1. AGRUPAR LOS CUBOS DE LA SESSION
            // Ejemplo: Si en el carrito hay [1, 1, 3], esto lo agrupa en:
            // Cubo 1 -> Cantidad: 2
            // Cubo 3 -> Cantidad: 1
            var agrupacionCubos = idsCubos.GroupBy(id => id).ToList();

            List<int> idsUnicos = agrupacionCubos.Select(g => g.Key).ToList();
            List<Cubo> cubosBD = await this.context.Cubos
                .Where(c => idsUnicos.Contains(c.IdCubo))
                .ToListAsync();

            foreach (var grupo in agrupacionCubos)
            {
                int idCubo = grupo.Key;
                int cantidad = grupo.Count();

                // Buscamos la info del cubo para sacar el precio
                Cubo cuboInfo = cubosBD.FirstOrDefault(c => c.IdCubo == idCubo);

                if (cuboInfo != null)
                {
                    // Creamos el registro para esta línea del carrito
                    Compra nuevaCompra = new Compra
                    {
                        IdUsuario = idUsuario,
                        IdCubo = idCubo,
                        Cantidad = cantidad,
                        Precio = cuboInfo.Precio, // Guarda el precio unitario
                        FechaCompra = DateTime.Now
                    };

                    // Lo añadimos al contexto
                    await this.context.Compras.AddAsync(nuevaCompra);
                }
            }
            await this.context.SaveChangesAsync();
        }

    }
}
