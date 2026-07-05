using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class TipoReproduccionRepository
    {
        private readonly AppDbContext _context;

        public TipoReproduccionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoReproduccion>> ObtenerTodosAsync()
        {
            return await _context.TiposReproduccion
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<TipoReproduccion?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposReproduccion
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TipoReproduccion?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.TiposReproduccion
                .FirstOrDefaultAsync(t => t.Nombre == nombre);
        }

        public async Task CrearAsync(TipoReproduccion tipoReproduccion)
        {
            _context.TiposReproduccion.Add(tipoReproduccion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(TipoReproduccion tipoReproduccion)
        {
            _context.TiposReproduccion.Update(tipoReproduccion);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstaUsadoEnServiciosAsync(int tipoReproduccionId)
        {
            return await _context.ServiciosReproductivos
                .AnyAsync(s => s.TipoReproduccionId == tipoReproduccionId);
        }

        public async Task EliminarAsync(TipoReproduccion tipoReproduccion)
        {
            _context.TiposReproduccion.Remove(tipoReproduccion);
            await _context.SaveChangesAsync();
        }
    }
}