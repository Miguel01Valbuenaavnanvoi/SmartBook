using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBook.Domain.Entities
{
    [Table("DetalleVentas")]
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public Venta Venta { get; set; }
        public int LibroId { get; set; }
        public Libro Libro { get; set; }
        public string Lote { get; set; }
        public int Unidades { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Subtotal { get; set; }

       
       
       
    }
}