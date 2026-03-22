using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCoreCubosJorge.Models
{
    [Table("Marcas")]
    public class Marca
    {
        [Key]
        [Column("IdMarca")]
        public int IdMarca { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }
    }
}
