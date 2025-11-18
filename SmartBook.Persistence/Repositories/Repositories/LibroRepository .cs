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
    public class LibroRepository : ILibroRepository
    {
        private readonly AppDbContext _context;

        public LibroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Libro> CrearAsync(Libro libro)
        {
            libro.Stock = 0;
            libro.FechaCreacion = DateTime.Now;
            await _context.Libros.AddAsync(libro);
            await _context.SaveChangesAsync();
            return libro;
        }

        public async Task<Libro> ObtenerPorIdAsync(int id)
        {
            return await _context.Libros
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<Libro>> ObtenerTodosAsync(
            string nombre = null,
            string nivel = null,
            int? tipo = null,
            string editorial = null,
            int? edicion = null)
        {
            var query = _context.Libros.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
            {
                query = query.Where(l => l.Nombre.Contains(nombre));
            }

            if (!string.IsNullOrEmpty(nivel))
            {
                query = query.Where(l => l.Nivel == nivel);
            }

            if (tipo.HasValue)
            {
                query = query.Where(l => l.Tipo == tipo.Value);
            }

            if (!string.IsNullOrEmpty(editorial))
            {
                query = query.Where(l => l.Editorial.Contains(editorial));
            }

            if (edicion.HasValue)
            {
                query = query.Where(l => l.Edicion == edicion.Value);
            }

            return await query.OrderBy(l => l.Nombre).ToListAsync();
        }

        public async Task<bool> ActualizarAsync(Libro libro)
        {
            libro.FechaActualizacion = DateTime.Now;
            _context.Libros.Update(libro);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarStockAsync(int libroId, int cantidad)
        {
            var libro = await _context.Libros.FindAsync(libroId);
            if (libro == null)
            {
                return false;
            }

            libro.Stock += cantidad;
            libro.FechaActualizacion = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExisteLibroAsync(
            string nombre,
            string nivel,
            int tipo,
            int edicion,
            int? idExcluir = null)
        {
            var query = _context.Libros.AsNoTracking().AsQueryable();

            query = query.Where(l =>
                l.Nombre == nombre &&
                l.Nivel == nivel &&
                l.Tipo == tipo &&
                l.Edicion == edicion
            );

            if (idExcluir.HasValue)
            {
                query = query.Where(l => l.Id != idExcluir.Value);
            }

            return await query.AnyAsync();
        }
    }
}