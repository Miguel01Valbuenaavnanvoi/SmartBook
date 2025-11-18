
using SmartBook.Domain.Enums;
using System;
using System.Collections.Generic;

namespace SmartBook.Domain.Entities
{
    public class Libro
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Nivel { get; set; }
        public int Stock { get; set; }
        public int Tipo { get; set; }
        public string Editorial { get; set; }
        public int Edicion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }

        // Propiedades de navegación
        public ICollection<DetalleVenta> DetalleVentas { get; set; }
        public ICollection<Ingreso> Ingresos { get; set; }
    }
    
}
