using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCoreCubosJorge.Models
{
    [Table("Compras")]
    public class Compra
    {
        [Key]
        [Column("IdCompra")]
        public int IdCompra { get; set; }
        [Column("IdUsuario")]
        public int IdUsuario { get; set; }
        [Column("IdCubo")]
        public int IdCubo { get; set; }
        [Column("Cantidad")]
        public int Cantidad { get; set; }
        [Column("Precio")]
        public decimal Precio { get; set; }
        [Column("FechaCompra")]
        public DateTime FechaCompra { get; set; }
    }
}
