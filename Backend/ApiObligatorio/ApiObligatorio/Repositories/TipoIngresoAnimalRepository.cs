using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class TipoIngresoAnimalRepository
    {
        private readonly AppDbContext _context;

        public TipoIngresoAnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoIngresoAnimal>> ObtenerTodosAsync()
        {
            return await _context.TiposIngresoAnimal
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<TipoIngresoAnimal?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposIngresoAnimal
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TipoIngresoAnimal?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.TiposIngresoAnimal
                .FirstOrDefaultAsync(t => t.Nombre == nombre);
        }

        public async Task CrearAsync(TipoIngresoAnimal tipoIngresoAnimal)
        {
            _context.TiposIngresoAnimal.Add(tipoIngresoAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(TipoIngresoAnimal tipoIngresoAnimal)
        {
            _context.TiposIngresoAnimal.Update(tipoIngresoAnimal);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EstaUsadoEnIngresosAsync(int tipoIngresoAnimalId)
        {
            return await _context.IngresosAnimal
                .AnyAsync(i => i.TipoIngresoAnimalId == tipoIngresoAnimalId);
        }
        public async Task EliminarAsync(TipoIngresoAnimal tipoIngresoAnimal)
        {
            _context.TiposIngresoAnimal.Remove(tipoIngresoAnimal);
            await _context.SaveChangesAsync();
        }
    }
}