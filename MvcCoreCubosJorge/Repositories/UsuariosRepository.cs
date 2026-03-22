using Microsoft.EntityFrameworkCore;
using MvcCoreCubosJorge.Data;
using MvcCoreCubosJorge.Models;
using MvcCoreCubosJorge.Helpers;
using System.Threading.Tasks;

namespace MvcCoreCubosJorge.Repositories
{
    public class UsuariosRepository
    {
        private CubosContext context;

        public UsuariosRepository(CubosContext context)
        {
            this.context = context;
        }

        public async Task<bool> RegisterUserAsync(string nombre, string email, string password, string rol, string imagenPerfil)
        {
            using var transaction = await this.context.Database.BeginTransactionAsync();

            try
            {
                Usuario user = new Usuario
                {
                    Nombre = nombre,
                    Email = email,
                    Password = password,
                    Rol = rol,
                    ImagenPerfil = imagenPerfil
                };

                await this.context.Usuarios.AddAsync(user);
                await this.context.SaveChangesAsync();

                SeguridadUsuario userSecurity = new SeguridadUsuario
                {
                    IdUsuario = user.IdUsuario,
                    Salt = HelperTools.GenerateSalt(),
                };

                userSecurity.PasswordHash = HelperCryptography.EncryptPassword(password, userSecurity.Salt);

                await this.context.SeguridadUsuarios.AddAsync(userSecurity);
                await this.context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;

            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }


        }

        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            Usuario user = await this.context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if(user == null)
            {
                return null;
            }
            else
            {
                SeguridadUsuario userSecurity = await this.context.SeguridadUsuarios
                    .FirstOrDefaultAsync(s => s.IdUsuario == user.IdUsuario);
                string salt = userSecurity.Salt;
                byte[] temp =
                    HelperCryptography.EncryptPassword(password, salt);
                //RECUPERAMOS LOS BYTES[] DEL PASSWORD DE LA BBDD 
                byte[] passBytes = userSecurity.PasswordHash;
                bool response =
                HelperTools.CompareArrays(temp, passBytes);
                if (response == true)
                {
                    return user;
                }
                else
                {
                    return null;
                }

            }
        }

        public async Task<Usuario> GetUsuarioAsync(int IdUsuario)
        {
            return await this.context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == IdUsuario);
        }



        //private async Task<int> GetMaxIdUsuarioAsync()
        //{
        //    if (this.context.Usuarios.Count() == 0)
        //    {
        //        return 1;
        //    }
        //    else
        //    {
        //        return await this.context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
        //    }
        //}

    }
}
