using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCubosCarritoJuernes.Models
{
    [Table("COMPRA")]
    public class Compra
    {
        [Key]
        [Column("id_compra")]
        public int idCompra { get; set; }
        [Column("id_cubo")]
        public int idCubo { get; set; }
        [Column("cantidad")]
        public int cantidad { get; set; }
        [Column("precio")]
        public int precio { get; set; }
        [Column("fechapedido")]
        public DateTime fechaPedido { get; set; }

        public Compra(int idCompra, int idCubo, int cantidad, int precio, DateTime fechaPedido)
        { }
    }
}
