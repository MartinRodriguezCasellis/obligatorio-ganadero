using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class MovimientoPredioRepository
    {
        private readonly AppDbContext _context;

        public MovimientoPredioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MovimientoPredio>> ObtenerTodosAsync()
        {
            return await _context.MovimientosPredio
                .Include(m => m.Animal)
                .Include(m => m.Predio)
                .Include(m => m.RegistradoPor)
                .OrderByDescending(m => m.FechaDesde)
                .ToListAsync();
        }

        public async Task<MovimientoPredio?> ObtenerPorIdAsync(int id)
        {
            return await _context.MovimientosPredio
                .Include(m => m.Animal)
                .Include(m => m.Predio)
                .Include(m => m.RegistradoPor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<MovimientoPredio?> ObtenerMovimientoActualPorAnimalAsync(int animalId)
        {
            return await _context.MovimientosPredio
                .Include(m => m.Animal)
                .Include(m => m.Predio)
                .Include(m => m.RegistradoPor)
                .FirstOrDefaultAsync(m => m.AnimalId == animalId && m.FechaHasta == null);
        }

        public async Task MoverAnimalAsync(
            int animalId,
            int predioNuevoId,
            DateTime fecha,
            string? observacion,
            int registradoPorId)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "CALL sp_mover_animal({0}, {1}, {2}, {3}, {4})",
                animalId,
                predioNuevoId,
                fecha,
                observacion,
                registradoPorId
            );
        }
    }
}