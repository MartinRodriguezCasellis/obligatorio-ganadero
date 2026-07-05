using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class PredioRepository
    {
        private readonly AppDbContext _context;

        public PredioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Predio>> ObtenerTodosAsync()
        {
            return await _context.Predios
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Predio?> ObtenerPorIdAsync(int id)
        {
            return await _context.Predios
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Predio?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.Predios
                .FirstOrDefaultAsync(p => p.Nombre == nombre);
        }

        public async Task CrearAsync(Predio predio)
        {
            _context.Predios.Add(predio);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Predio predio)
        {
            _context.Predios.Update(predio);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstaUsadoEnMovimientosAsync(int predioId)
        {
            return await _context.MovimientosPredio
                .AnyAsync(m => m.PredioId == predioId);
        }

        public async Task EliminarAsync(Predio predio)
        {
            _context.Predios.Remove(predio);
            await _context.SaveChangesAsync();
        }
    }
}