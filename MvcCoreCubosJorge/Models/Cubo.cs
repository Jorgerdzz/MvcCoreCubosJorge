using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCoreCubosJorge.Models
{
    [Table("Cubos")]
    public class Cubo
    {
        [Key]
        [Column("IdCubo")]
        public int IdCubo { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }
        [Column("IdMarca")]
        public int IdMarca { get; set; }
        [Column("Modelo")]
        public string Modelo { get; set; }
        [Column("Precio")]
        public decimal Precio { get; set; }
        [Column("Imagen")]
        public string Imagen { get; set; }
    }
}
