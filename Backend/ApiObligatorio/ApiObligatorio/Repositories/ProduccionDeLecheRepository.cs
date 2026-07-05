using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class ProduccionLecheRepository
    {
        private readonly AppDbContext _context;

        public ProduccionLecheRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProduccionLeche>> ObtenerTodasAsync()
        {
            return await _context.ProduccionesLeche
                .Include(p => p.Animal)
                .Include(p => p.RegistradoPor)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        public async Task<ProduccionLeche?> ObtenerPorIdAsync(int id)
        {
            return await _context.ProduccionesLeche
                .Include(p => p.Animal)
                .Include(p => p.RegistradoPor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<ProduccionLeche>> ObtenerPorAnimalAsync(int animalId)
        {
            return await _context.ProduccionesLeche
                .Include(p => p.Animal)
                .Include(p => p.RegistradoPor)
                .Where(p => p.AnimalId == animalId)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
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

        public async Task CrearAsync(ProduccionLeche produccionLeche)
        {
            _context.ProduccionesLeche.Add(produccionLeche);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(ProduccionLeche produccionLeche)
        {
            _context.ProduccionesLeche.Update(produccionLeche);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(ProduccionLeche produccionLeche)
        {
            _context.ProduccionesLeche.Remove(produccionLeche);
            await _context.SaveChangesAsync();
        }
    }
}