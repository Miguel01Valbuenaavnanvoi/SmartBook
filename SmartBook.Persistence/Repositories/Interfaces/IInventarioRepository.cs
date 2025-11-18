using SmartBook.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Repositories.Interfaces
{
    public interface IInventarioRepository
    {
        Task<List<(Ingreso ingreso, Libro libro, int unidadesVendidas)>> ObtenerInventarioPorLoteAsync(string lote);
        Task<int> ObtenerStockDisponiblePorLoteAsync(string lote, int libroId);
        Task<List<(string lote, int stockDisponible)>> ObtenerStockPorLibroAsync(int libroId);
    }
}