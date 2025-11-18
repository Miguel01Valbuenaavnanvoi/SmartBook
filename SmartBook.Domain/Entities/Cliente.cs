using System;
using System.Collections.Generic;

namespace SmartBook.Domain.Entities
{

    public class Cliente
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }

        // Propiedades de navegación
        public ICollection<Venta> Ventas { get; set; }
    }
}