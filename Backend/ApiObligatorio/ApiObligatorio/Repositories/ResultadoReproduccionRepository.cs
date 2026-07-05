using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class ResultadoReproduccionRepository
    {
        private readonly AppDbContext _context;

        public ResultadoReproduccionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ResultadoReproduccion>> ObtenerTodosAsync()
        {
            return await _context.ResultadosReproduccion
                .OrderBy(r => r.Nombre)
                .ToListAsync();
        }

        public async Task<ResultadoReproduccion?> ObtenerPorIdAsync(int id)
        {
            return await _context.ResultadosReproduccion
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ResultadoReproduccion?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.ResultadosReproduccion
                .FirstOrDefaultAsync(r => r.Nombre == nombre);
        }

        public async Task CrearAsync(ResultadoReproduccion resultadoReproduccion)
        {
            _context.ResultadosReproduccion.Add(resultadoReproduccion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(ResultadoReproduccion resultadoReproduccion)
        {
            _context.ResultadosReproduccion.Update(resultadoReproduccion);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstaUsadoEnServiciosAsync(int resultadoReproduccionId)
        {
            return await _context.ServiciosReproductivos
                .AnyAsync(s => s.ResultadoReproduccionId == resultadoReproduccionId);
        }

        public async Task EliminarAsync(ResultadoReproduccion resultadoReproduccion)
        {
            _context.ResultadosReproduccion.Remove(resultadoReproduccion);
            await _context.SaveChangesAsync();
        }
    }
}