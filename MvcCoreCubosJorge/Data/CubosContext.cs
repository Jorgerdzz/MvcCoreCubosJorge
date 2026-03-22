using Microsoft.EntityFrameworkCore;
using MvcCoreCubosJorge.Models;

namespace MvcCoreCubosJorge.Data
{
    public class CubosContext: DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> options): base(options) { }

        public DbSet<Cubo> Cubos { get; set; }

        public DbSet<Marca> Marcas { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<SeguridadUsuario> SeguridadUsuarios { get; set; }

        public DbSet<Compra> Compras { get; set; }

    }
}
