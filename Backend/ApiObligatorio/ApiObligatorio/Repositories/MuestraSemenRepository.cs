using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class MuestraSemenRepository
    {
        private readonly AppDbContext _context;

        public MuestraSemenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MuestraSemen>> ObtenerTodasAsync()
        {
            return await _context.MuestrasSemen
                .Include(m => m.DonanteAnimal)
                .Include(m => m.Raza)
                .Include(m => m.RegistradoPor)
                .OrderByDescending(m => m.FechaRegistro)
                .ToListAsync();
        }

        public async Task<MuestraSemen?> ObtenerPorIdAsync(int id)
        {
            return await _context.MuestrasSemen
                .Include(m => m.DonanteAnimal)
                .Include(m => m.Raza)
                .Include(m => m.RegistradoPor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<MuestraSemen?> ObtenerPorCodigoAsync(string codigo)
        {
            return await _context.MuestrasSemen
                .FirstOrDefaultAsync(m => m.Codigo == codigo);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task<bool> ExisteRazaAsync(int razaId)
        {
            return await _context.Razas
                .AnyAsync(r => r.Id == razaId);
        }

        public async Task<int?> ObtenerRazaIdAnimalAsync(int animalId)
        {
            return await _context.Animales
                .Where(a => a.Id == animalId)
                .Select(a => (int?)a.RazaId)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteAnimalActivoAsync(int animalId)
        {
            return await _context.Animales
                .AnyAsync(a => a.Id == animalId && a.Activo);
        }

        public async Task<bool> AnimalActivoEsMachoAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.Activo &&
                    a.SexoAnimal.Nombre == "Macho"
                );
        }

        public async Task<bool> TieneServiciosReproductivosAsync(int muestraSemenId)
        {
            return await _context.ServiciosReproductivos
                .AnyAsync(s => s.MuestraSemenId == muestraSemenId);
        }

        public async Task CrearAsync(MuestraSemen muestraSemen)
        {
            _context.MuestrasSemen.Add(muestraSemen);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(MuestraSemen muestraSemen)
        {
            _context.MuestrasSemen.Update(muestraSemen);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(MuestraSemen muestraSemen)
        {
            _context.MuestrasSemen.Remove(muestraSemen);
            await _context.SaveChangesAsync();
        }
    }
}