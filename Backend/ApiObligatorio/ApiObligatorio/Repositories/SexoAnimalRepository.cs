using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class SexoAnimalRepository
    {
        private readonly AppDbContext _context;

        public SexoAnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SexoAnimal>> ObtenerTodosAsync()
        {
            return await _context.SexosAnimal
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<SexoAnimal?> ObtenerPorIdAsync(int id)
        {
            return await _context.SexosAnimal
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SexoAnimal?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.SexosAnimal
                .FirstOrDefaultAsync(s => s.Nombre == nombre);
        }

        public async Task CrearAsync(SexoAnimal sexoAnimal)
        {
            _context.SexosAnimal.Add(sexoAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(SexoAnimal sexoAnimal)
        {
            _context.SexosAnimal.Update(sexoAnimal);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(SexoAnimal sexoAnimal)
        {
            _context.SexosAnimal.Remove(sexoAnimal);
            await _context.SaveChangesAsync();
        }
    }
}