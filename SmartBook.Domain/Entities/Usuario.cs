
using SmartBook.Domain.Enums;
using System;
using System.Collections.Generic;

namespace SmartBook.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Password { get; set; }
        public string Nombres { get; set; }
        public string Email { get; set; }
        public int Rol { get; set; }
        public bool CuentaVerificada { get; set; }
        public bool CuentaActiva { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }

        // Propiedades de navegación
        public ICollection<Venta> Ventas { get; set; }
    }
}
