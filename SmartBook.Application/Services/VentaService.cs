using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class VentaService
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;
        private readonly PdfService _pdfService;
        private readonly IMapper _mapper;

        public VentaService(
            AppDbContext context,
            EmailService emailService,
            PdfService pdfService,
            IMapper mapper)
        {
            _context = context;
            _emailService = emailService;
            _pdfService = pdfService;
            _mapper = mapper;
        }

        public async Task<VentaResponseDto> CrearAsync(VentaRequestDto request, int usuarioId)
        {
            
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Validar cliente
                var cliente = await _context.Clientes
                    .FirstOrDefaultAsync(c => c.Identificacion == request.ClienteIdentificacion);

                if (cliente is null)
                {
                    throw new NotFoundException($"No se encontró un cliente con identificación {request.ClienteIdentificacion}");
                }

                // Validar unidades positivas
                if (request.Detalles.Any(d => d.Unidades <= 0))
                {
                    throw new ValidationException("Las unidades deben ser mayores a 0");
                }

                // Validar disponibilidad de stock por cada detalle
                decimal total = 0;
                var detallesValidados = new List<(DetalleVentaRequestDto detalle, Libro libro, Ingreso ingreso)>();

                foreach (var detalle in request.Detalles)
                {
                    // Obtener libro con tracking para actualizar stock
                    var libro = await _context.Libros
                        .FirstOrDefaultAsync(l => l.Id == detalle.LibroId);

                    if (libro == null)
                    {
                        throw new NotFoundException($"No se encontró el libro con ID {detalle.LibroId}");
                    }

                    // Verificar stock disponible (asumiendo que hay una propiedad Stock en Libro)
                    if (libro.Stock < detalle.Unidades)
                    {
                        throw new BusinessException($"Stock insuficiente para el libro '{libro.Nombre}'. Disponible: {libro.Stock}, Solicitado: {detalle.Unidades}");
                    }

                    // Obtener información del ingreso para el precio
                    var ingreso = await _context.Ingresos
                        .Where(i => i.Lote == detalle.Lote && i.LibroId == detalle.LibroId)
                        .FirstOrDefaultAsync();

                    if (ingreso == null)
                    {
                        throw new NotFoundException($"No se encontró información de precio para el lote {detalle.Lote}");
                    }

                    total += ingreso.ValorVentaPublico * detalle.Unidades;
                    detallesValidados.Add((detalle, libro, ingreso));
                }

                // Crear venta
                var venta = new Venta
                {
                    NumeroReciboPago = request.NumeroReciboPago,
                    ClienteId = cliente.Id,
                    UsuarioId = usuarioId,
                    Observaciones = request.Observaciones,
                    Total = total,
                    FechaCreacion = DateTime.Now
                };

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync(); // Guardar para obtener el ID

                // Crear detalles y actualizar stock
                foreach (var (detalle, libro, ingreso) in detallesValidados)
                {
                    var detalleVenta = new DetalleVenta
                    {
                        VentaId = venta.Id,
                        LibroId = detalle.LibroId,
                        Lote = detalle.Lote,
                        Unidades = detalle.Unidades,
                        ValorUnitario = ingreso.ValorVentaPublico,
                        Subtotal = ingreso.ValorVentaPublico * detalle.Unidades
                    };

                    _context.DetalleVentas.Add(detalleVenta);

                    // Actualizar stock del libro (restar unidades)
                    libro.Stock -= detalle.Unidades;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Obtener venta completa con relaciones (Include para cargar navegación)
                var ventaCompleta = await _context.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Usuario)
                    .Include(v => v.DetalleVentas)
                        .ThenInclude(dv => dv.Libro)
                    .FirstOrDefaultAsync(v => v.Id == venta.Id);

                // Generar PDF y enviar correo
                var pdfBytes = await _pdfService.GenerarComprobanteVentaAsync(ventaCompleta, cliente);
                await _emailService.EnviarCorreoComprobanteVentaAsync(
                    cliente.Email,
                    cliente.Nombres,
                    pdfBytes,
                    request.NumeroReciboPago
                );

                return _mapper.Map<VentaResponseDto>(ventaCompleta);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<VentaResponseDto> ObtenerPorIdAsync(int id)
        {
            var venta = await _context.Ventas
                .Include(c => c.Cliente)
                .Include(u => u.Usuario)
                .Include(dv => dv.DetalleVentas)
                    .ThenInclude(dv => dv.Libro)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                throw new NotFoundException($"No se encontró la venta con ID {id}");
            }

            return _mapper.Map<VentaResponseDto>(venta);
        }


        public async Task<List<VentaResponseDto>> ObtenerTodosAsync(
    DateTime? desde = null,
    DateTime? hasta = null,
    string clienteIdentificacion = null,
    int? libroId = null)
        {
            var query = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(dv => dv.Libro)
                .AsQueryable();

            // Aplicar filtros
            if (desde.HasValue)
            {
                query = query.Where(v => v.FechaCreacion >= desde.Value);
            }

            if (hasta.HasValue)
            {
                query = query.Where(v => v.FechaCreacion <= hasta.Value);
            }

            if (!string.IsNullOrEmpty(clienteIdentificacion))
            {
                query = query.Where(v => v.Cliente.Identificacion == clienteIdentificacion);
            }

            if (libroId.HasValue)
            {
                query = query.Where(v => v.DetalleVentas.Any(dv => dv.LibroId == libroId.Value));
            }

            var ventas = await query.ToListAsync();

           
            if (ventas == null || ventas.Count == 0)
            {
                throw new NotFoundException("No se encontraron ventas con los criterios especificados");
            }

            return _mapper.Map<List<VentaResponseDto>>(ventas);
        }
    }
}