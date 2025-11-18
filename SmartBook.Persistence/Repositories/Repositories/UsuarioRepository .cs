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
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            usuario.FechaCreacion = DateTime.Now;
            usuario.CuentaActiva = false;
            usuario.CuentaVerificada = false;

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> ObtenerPorIdAsync(int id)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario> ObtenerPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Identificacion == identificacion);
        }

        public async Task<List<Usuario>> ObtenerTodosAsync(string nombres = null, int? rol = null)
        {
            var query = _context.Usuarios.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(nombres))
            {
                query = query.Where(u => u.Nombres.Contains(nombres));
            }

            if (rol.HasValue)
            {
                query = query.Where(u => u.Rol == rol.Value);
            }

            return await query.OrderBy(u => u.Nombres).ToListAsync();
        }

        public async Task<bool> ActualizarAsync(Usuario usuario)
        {
            usuario.FechaActualizacion = DateTime.Now;
            _context.Usuarios.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExisteIdentificacionAsync(string identificacion, int? idExcluir = null)
        {
            var query = _context.Usuarios.AsNoTracking().AsQueryable();

            if (idExcluir.HasValue)
            {
                query = query.Where(u => u.Id != idExcluir.Value);
            }

            return await query.AnyAsync(u => u.Identificacion == identificacion);
        }

        public async Task<bool> ExisteEmailAsync(string email, int? idExcluir = null)
        {
            var query = _context.Usuarios.AsNoTracking().AsQueryable();

            if (idExcluir.HasValue)
            {
                query = query.Where(u => u.Id != idExcluir.Value);
            }

            return await query.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> VerificarCuentaAsync(string email)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                return false;
            }

            usuario.CuentaVerificada = true;
            usuario.CuentaActiva = true;
            usuario.FechaActualizacion = DateTime.Now;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarPasswordAsync(string email, string nuevaPassword)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                return false;
            }

            usuario.Password = nuevaPassword;
            usuario.FechaActualizacion = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }
    }
}