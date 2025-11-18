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
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente> CrearAsync(Cliente cliente)
        {
            cliente.FechaCreacion = DateTime.Now;
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        public async Task<Cliente> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Cliente>> ObtenerTodosAsync(string nombres = null)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(nombres))
            {
                query = query.Where(c => c.Nombres.Contains(nombres));
            }

            return await query.OrderBy(c => c.Nombres).ToListAsync();
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            cliente.FechaActualizacion = DateTime.Now;
            _context.Clientes.Update(cliente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (idExcluir.HasValue)
            {
                query = query.Where(c => c.Id != idExcluir.Value);
            }

            return await query.AnyAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> ExisteEmailAsync(string email, int? idExcluir = null)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (idExcluir.HasValue)
            {
                query = query.Where(c => c.Id != idExcluir.Value);
            }

            return await query.AnyAsync(c => c.Email == email);
        }

        public async Task<bool> ExisteCelularAsync(string celular, int? idExcluir = null)
        {
            var query = _context.Clientes.AsNoTracking().AsQueryable();

            if (idExcluir.HasValue)
            {
                query = query.Where(c => c.Id != idExcluir.Value);
            }

            return await query.AnyAsync(c => c.Celular == celular);
        }
    }
}