using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class RazaRepository
    {
        private readonly AppDbContext _context;

        public RazaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Raza>> ObtenerTodasAsync()
        {
            return await _context.Razas
                .Include(r => r.Especie)
                .OrderBy(r => r.Nombre)
                .ToListAsync();
        }

        public async Task<Raza?> ObtenerPorIdAsync(int id)
        {
            return await _context.Razas
                .Include(r => r.Especie)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Raza?> ObtenerPorNombreYEspecieAsync(string nombre, int especieId)
        {
            return await _context.Razas
                .FirstOrDefaultAsync(r => r.Nombre == nombre && r.EspecieId == especieId);
        }

        public async Task<bool> ExisteEspecieAsync(int especieId)
        {
            return await _context.Especies
                .AnyAsync(e => e.Id == especieId);
        }

        public async Task CrearAsync(Raza raza)
        {
            _context.Razas.Add(raza);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Raza raza)
        {
            _context.Razas.Update(raza);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Raza raza)
        {
            raza.Activo = false;
            _context.Razas.Update(raza);
            await _context.SaveChangesAsync();
        }
    }
}