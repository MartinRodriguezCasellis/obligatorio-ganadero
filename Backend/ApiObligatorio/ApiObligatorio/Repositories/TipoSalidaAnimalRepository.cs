using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class TipoSalidaAnimalRepository
    {
        private readonly AppDbContext _context;

        public TipoSalidaAnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoSalidaAnimal>> ObtenerTodosAsync()
        {
            return await _context.TiposSalidaAnimal
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<TipoSalidaAnimal?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposSalidaAnimal
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TipoSalidaAnimal?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.TiposSalidaAnimal
                .FirstOrDefaultAsync(t => t.Nombre == nombre);
        }

        public async Task CrearAsync(TipoSalidaAnimal tipoSalidaAnimal)
        {
            _context.TiposSalidaAnimal.Add(tipoSalidaAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(TipoSalidaAnimal tipoSalidaAnimal)
        {
            _context.TiposSalidaAnimal.Update(tipoSalidaAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstaUsadoEnSalidasAsync(int tipoSalidaAnimalId)
        {
            return await _context.SalidasAnimal
                .AnyAsync(s => s.TipoSalidaAnimalId == tipoSalidaAnimalId);
        }

        public async Task EliminarAsync(TipoSalidaAnimal tipoSalidaAnimal)
        {
            _context.TiposSalidaAnimal.Remove(tipoSalidaAnimal);
            await _context.SaveChangesAsync();
        }
    }
}