using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class IngresoAnimalRepository
    {
        private readonly AppDbContext _context;

        public IngresoAnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<IngresoAnimal>> ObtenerTodosAsync()
        {
            return await _context.IngresosAnimal
                .Include(i => i.Animal)
                .Include(i => i.TipoIngresoAnimal)
                .Include(i => i.RegistradoPor)
                .OrderByDescending(i => i.FechaIngreso)
                .ToListAsync();
        }

        public async Task<IngresoAnimal?> ObtenerPorIdAsync(int id)
        {
            return await _context.IngresosAnimal
                .Include(i => i.Animal)
                .Include(i => i.TipoIngresoAnimal)
                .Include(i => i.RegistradoPor)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IngresoAnimal?> ObtenerPorAnimalIdAsync(int animalId)
        {
            return await _context.IngresosAnimal
                .Include(i => i.Animal)
                .Include(i => i.TipoIngresoAnimal)
                .Include(i => i.RegistradoPor)
                .FirstOrDefaultAsync(i => i.AnimalId == animalId);
        }

        public async Task<bool> ExisteAnimalAsync(int animalId)
        {
            return await _context.Animales
                .AnyAsync(a => a.Id == animalId);
        }

        public async Task<bool> AnimalTieneIngresoAsync(int animalId)
        {
            return await _context.IngresosAnimal
                .AnyAsync(i => i.AnimalId == animalId);
        }

        public async Task<bool> ExisteTipoIngresoAnimalActivoAsync(int tipoIngresoAnimalId)
        {
            return await _context.TiposIngresoAnimal
                .AnyAsync(t => t.Id == tipoIngresoAnimalId && t.Activo);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task CrearAsync(IngresoAnimal ingresoAnimal)
        {
            _context.IngresosAnimal.Add(ingresoAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(IngresoAnimal ingresoAnimal)
        {
            _context.IngresosAnimal.Update(ingresoAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(IngresoAnimal ingresoAnimal)
        {
            _context.IngresosAnimal.Remove(ingresoAnimal);
            await _context.SaveChangesAsync();
        }
    }
}