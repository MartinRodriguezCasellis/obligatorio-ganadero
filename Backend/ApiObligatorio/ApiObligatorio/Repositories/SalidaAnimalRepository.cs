using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class SalidaAnimalRepository
    {
        private readonly AppDbContext _context;

        public SalidaAnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SalidaAnimal>> ObtenerTodasAsync()
        {
            return await _context.SalidasAnimal
                .Include(s => s.Animal)
                .Include(s => s.TipoSalidaAnimal)
                .Include(s => s.RegistradoPor)
                .Include(s => s.ProduccionCarne)
                .OrderByDescending(s => s.Fecha)
                .ToListAsync();
        }

        public async Task<SalidaAnimal?> ObtenerPorIdAsync(int id)
        {
            return await _context.SalidasAnimal
                .Include(s => s.Animal)
                .Include(s => s.TipoSalidaAnimal)
                .Include(s => s.RegistradoPor)
                .Include(s => s.ProduccionCarne)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ExisteAnimalActivoAsync(int animalId)
        {
            return await _context.Animales
                .AnyAsync(a => a.Id == animalId && a.Activo);
        }

        public async Task<bool> TieneSalidaRegistradaAsync(int animalId)
        {
            return await _context.SalidasAnimal
                .AnyAsync(s => s.AnimalId == animalId);
        }

        public async Task<bool> ExisteTipoSalidaAnimalActivoAsync(int tipoSalidaAnimalId)
        {
            return await _context.TiposSalidaAnimal
                .AnyAsync(t => t.Id == tipoSalidaAnimalId && t.Activo);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task<MovimientoPredio?> ObtenerMovimientoActualPorAnimalAsync(int animalId)
        {
            return await _context.MovimientosPredio
                .FirstOrDefaultAsync(m => m.AnimalId == animalId && m.FechaHasta == null);
        }

        public async Task<MovimientoPredio?> ObtenerUltimoMovimientoPorAnimalAsync(int animalId)
        {
            return await _context.MovimientosPredio
                .OrderByDescending(m => m.FechaDesde)
                .FirstOrDefaultAsync(m => m.AnimalId == animalId);
        }

        public async Task CrearAsync(SalidaAnimal salidaAnimal)
        {
            _context.SalidasAnimal.Add(salidaAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(SalidaAnimal salidaAnimal)
        {
            _context.SalidasAnimal.Update(salidaAnimal);
            await _context.SaveChangesAsync();
        }
    }
}