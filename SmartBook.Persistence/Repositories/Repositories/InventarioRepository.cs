using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Persistence.Data;
using SmartBook.Persistence.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly AppDbContext _context;

        public InventarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<(Ingreso ingreso, Libro libro, int unidadesVendidas)>>
            ObtenerInventarioPorLoteAsync(string lote)
        {
            var ingresos = await _context.Ingresos
                .Include(i => i.Libro)
                .AsNoTracking()
                .Where(i => i.Lote == lote)
                .ToListAsync();

            var resultado = new List<(Ingreso ingreso, Libro libro, int unidadesVendidas)>();

            foreach (var ingreso in ingresos)
            {
                var unidadesVendidas = await _context.DetalleVentas
                    .Where(dv => dv.Lote == lote && dv.LibroId == ingreso.LibroId)
                    .SumAsync(dv => (int?)dv.Unidades) ?? 0;

                resultado.Add((ingreso, ingreso.Libro, unidadesVendidas));
            }

            return resultado;
        }

        public async Task<int> ObtenerStockDisponiblePorLoteAsync(string lote, int libroId)
        {
            var ingreso = await _context.Ingresos
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Lote == lote && i.LibroId == libroId);

            if (ingreso == null)
            {
                return 0;
            }

            var unidadesVendidas = await _context.DetalleVentas
                .Where(dv => dv.Lote == lote && dv.LibroId == libroId)
                .SumAsync(dv => (int?)dv.Unidades) ?? 0;

            return ingreso.Unidades - unidadesVendidas;
        }

        public async Task<List<(string lote, int stockDisponible)>>
            ObtenerStockPorLibroAsync(int libroId)
        {
            var ingresos = await _context.Ingresos
                .AsNoTracking()
                .Where(i => i.LibroId == libroId)
                .ToListAsync();

            var resultado = new List<(string lote, int stockDisponible)>();

            foreach (var ingreso in ingresos)
            {
                var stock = await ObtenerStockDisponiblePorLoteAsync(ingreso.Lote, libroId);
                if (stock > 0)
                {
                    resultado.Add((ingreso.Lote, stock));
                }
            }

            return resultado;
        }
    }
}