using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class CeloRepository
    {
        private readonly AppDbContext _context;

        public CeloRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Celo>> ObtenerTodosAsync()
        {
            return await _context.Celos
                .Include(c => c.Animal)
                .Include(c => c.DetectadoPor)
                .Include(c => c.RegistradoPor)
                .OrderByDescending(c => c.FechaDeteccion)
                .ToListAsync();
        }

        public async Task<Celo?> ObtenerPorIdAsync(int id)
        {
            return await _context.Celos
                .Include(c => c.Animal)
                .Include(c => c.DetectadoPor)
                .Include(c => c.RegistradoPor)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExisteAnimalActivoAsync(int animalId)
        {
            return await _context.Animales
                .AnyAsync(a => a.Id == animalId && a.Activo);
        }

        public async Task<bool> AnimalActivoEsHembraAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.Activo &&
                    a.SexoAnimal.Nombre.ToLower() == "hembra"
                );
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task<bool> TieneServiciosReproductivosAsync(int celoId)
        {
            return await _context.ServiciosReproductivos
                .AnyAsync(s => s.CeloId == celoId);
        }

        public async Task CrearAsync(Celo celo)
        {
            _context.Celos.Add(celo);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Celo celo)
        {
            _context.Celos.Update(celo);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Celo celo)
        {
            _context.Celos.Remove(celo);
            await _context.SaveChangesAsync();
        }
    }
}