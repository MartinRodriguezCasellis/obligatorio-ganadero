using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class ProduccionCarneRepository
    {
        private readonly AppDbContext _context;

        public ProduccionCarneRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProduccionCarne>> ObtenerTodasAsync()
        {
            return await _context.ProduccionesCarne
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.Animal)
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.TipoSalidaAnimal)
                .Include(p => p.RegistradoPor)
                .OrderByDescending(p => p.FechaRegistro)
                .ToListAsync();
        }

        public async Task<ProduccionCarne?> ObtenerPorIdAsync(int id)
        {
            return await _context.ProduccionesCarne
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.Animal)
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.TipoSalidaAnimal)
                .Include(p => p.RegistradoPor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ProduccionCarne?> ObtenerPorSalidaAnimalIdAsync(int salidaAnimalId)
        {
            return await _context.ProduccionesCarne
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.Animal)
                .Include(p => p.SalidaAnimal)
                    .ThenInclude(s => s.TipoSalidaAnimal)
                .Include(p => p.RegistradoPor)
                .FirstOrDefaultAsync(p => p.SalidaAnimalId == salidaAnimalId);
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

        public async Task<TipoSalidaAnimal?> ObtenerTipoSalidaFaenaAsync()
        {
            return await _context.TiposSalidaAnimal
                .FirstOrDefaultAsync(t =>
                    t.Activo &&
                    t.Nombre.ToLower() == "faena"
                );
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

        public async Task CrearProduccionCarneConSalidaAsync(
            SalidaAnimal salidaAnimal,
            ProduccionCarne produccionCarne)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.SalidasAnimal.Add(salidaAnimal);
                await _context.SaveChangesAsync();

                produccionCarne.SalidaAnimalId = salidaAnimal.Id;

                _context.ProduccionesCarne.Add(produccionCarne);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ActualizarAsync(ProduccionCarne produccionCarne)
        {
            _context.ProduccionesCarne.Update(produccionCarne);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(ProduccionCarne produccionCarne)
        {
            _context.ProduccionesCarne.Remove(produccionCarne);
            await _context.SaveChangesAsync();
        }
    }
}