using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBook.Domain.Entities
{
   
    public class Venta
    {
        public int Id { get; set; }
        public string NumeroReciboPago { get; set; }

        [Column("Fecha")]
        public DateTime Fecha { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public string? Observaciones { get; set; }
        public decimal Total { get; set; }

        public DateTime FechaCreacion { get; set; }

        public ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}