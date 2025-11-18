using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Persistence.Data;
using SmartBook.Persistence.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly AppDbContext _context;

        public VentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CrearAsync(Venta venta)
        {
            venta.FechaCreacion = DateTime.Now;
            await _context.Ventas.AddAsync(venta);
            await _context.SaveChangesAsync();
            return venta.Id;
        }

        public async Task<bool> CrearDetalleAsync(DetalleVenta detalle)
        {
            await _context.DetalleVentas.AddAsync(detalle);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Venta> ObtenerPorIdAsync(int id)
        {

            /*
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(dv => dv.Libro)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);*/
            return await (from v in _context.Ventas
                               join c in _context.Clientes on v.ClienteId equals c.Id
                               join u in _context.Usuarios on v.UsuarioId equals u.Id
                               where v.Id == id
                               select  v
                               ).FirstOrDefaultAsync(); 
        }

        public async Task<List<Venta>> ObtenerTodosAsync(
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
                .AsNoTracking()
                .AsQueryable();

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

            return await query.OrderByDescending(v => v.FechaCreacion).ToListAsync();
        }

        public async Task<List<DetalleVenta>> ObtenerDetallesPorVentaIdAsync(int ventaId)
        {
            return await _context.DetalleVentas
                .Include(dv => dv.Libro)
                .AsNoTracking()
                .Where(dv => dv.VentaId == ventaId)
                .ToListAsync();
        }
    }
}