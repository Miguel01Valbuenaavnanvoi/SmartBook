using System;
using System.Collections.Generic;

namespace SmartBook.Domain.Dtos.Response
{
    public class VentaResponseDto
    {
        public int Id { get; set; }
        public string NumeroReciboPago { get; set; }

        public int ClienteId { get; set; }
        public string ClienteNombres { get; set; }
        public string ClienteIdentificacion { get; set; }

        public int UsuarioId { get; set; }
        public string UsuarioNombres { get; set; }

        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }

        public List<DetalleVentaResponseDto> Detalles { get; set; }
    }
}