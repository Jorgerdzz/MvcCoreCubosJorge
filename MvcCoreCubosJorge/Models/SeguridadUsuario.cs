using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCoreCubosJorge.Models
{
    [Table("SeguridadUsuario")]
    public class SeguridadUsuario
    {
        [Key]
        [Column("IdSeguridad")]
        public int IdSeguridad { get; set; }
        [Column("IdUsuario")]
        public int IdUsuario { get; set; }
        [Column("Salt")]
        public string Salt { get; set; }
        [Column("PasswordHash")]
        public byte[] PasswordHash { get; set; }
    }
}
