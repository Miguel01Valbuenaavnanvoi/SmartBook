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
    public class IngresoRepository : IIngresoRepository
    {
        private readonly AppDbContext _context;

        public IngresoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Ingreso> CrearAsync(Ingreso ingreso)
        {
            
            ingreso.Fecha = DateTime.Now;
            ingreso.FechaCreacion = DateTime.Now;

            await _context.Ingresos.AddAsync(ingreso);
            await _context.SaveChangesAsync();

            // Cargar con relaciones
            return await _context.Ingresos
                .Include(i => i.Libro)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == ingreso.Id);
        }

        public async Task<Ingreso> ObtenerPorIdAsync(int id)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Ingreso>> ObtenerTodosAsync(
            DateTime? desde = null,
            DateTime? hasta = null,
            string lote = null,
            int? libroId = null)
        {
            var query = _context.Ingresos
                .Include(i => i.Libro)
                .AsNoTracking()
                .AsQueryable();

            if (desde.HasValue)
            {
                query = query.Where(i => i.Fecha >= desde.Value);
            }

            if (hasta.HasValue)
            {
                query = query.Where(i => i.Fecha <= hasta.Value);
            }

            if (!string.IsNullOrEmpty(lote))
            {
                query = query.Where(i => i.Lote == lote);
            }

            if (libroId.HasValue)
            {
                query = query.Where(i => i.LibroId == libroId.Value);
            }

            return await query.OrderByDescending(i => i.Fecha).ToListAsync();
        }

        public async Task<string> GenerarCodigoLoteAsync()
        {
            string lote;
            bool existe;

            do
            {
                var fecha = DateTime.Now.ToString("yyyyMMddHHmmss");
                var random = new Random().Next(1000, 9999);
                lote = $"LOT-{fecha}-{random}";

                existe = await ExisteLoteAsync(lote);
            } while (existe);

            return lote;
        }

        public async Task<bool> ExisteLoteAsync(string lote)
        {
            return await _context.Ingresos
                .AsNoTracking()
                .AnyAsync(i => i.Lote == lote);
        }
    }
}