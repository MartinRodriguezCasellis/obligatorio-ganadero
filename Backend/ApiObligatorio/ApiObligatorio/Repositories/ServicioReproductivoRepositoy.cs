using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class ServicioReproductivoRepository
    {
        private readonly AppDbContext _context;

        public ServicioReproductivoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServicioReproductivo>> ObtenerTodosAsync()
        {
            return await _context.ServiciosReproductivos
                .Include(s => s.Hembra)
                .Include(s => s.Macho)
                .Include(s => s.MuestraSemen)
                .Include(s => s.TipoReproduccion)
                .Include(s => s.Celo)
                .Include(s => s.Responsable)
                .Include(s => s.RegistradoPor)
                .Include(s => s.ResultadoReproduccion)
                .OrderByDescending(s => s.Fecha)
                .ToListAsync();
        }

        public async Task<ServicioReproductivo?> ObtenerPorIdAsync(int id)
        {
            return await _context.ServiciosReproductivos
                .Include(s => s.Hembra)
                .Include(s => s.Macho)
                .Include(s => s.MuestraSemen)
                .Include(s => s.TipoReproduccion)
                .Include(s => s.Celo)
                .Include(s => s.Responsable)
                .Include(s => s.RegistradoPor)
                .Include(s => s.ResultadoReproduccion)
                .FirstOrDefaultAsync(s => s.Id == id);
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

        public async Task<bool> AnimalActivoEsMachoAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.Activo &&
                    a.SexoAnimal.Nombre.ToLower() == "macho"
                );
        }

        public async Task<bool> ExisteMuestraSemenAsync(int muestraSemenId)
        {
            return await _context.MuestrasSemen
                .AnyAsync(m => m.Id == muestraSemenId);
        }

        public async Task<bool> ExisteMuestraSemenDisponibleAsync(int muestraSemenId)
        {
            return await _context.MuestrasSemen
                .AnyAsync(m => m.Id == muestraSemenId && m.CantidadDisponible > 0);
        }

        public async Task<int?> ObtenerDonanteAnimalIdDeMuestraAsync(int muestraSemenId)
        {
            return await _context.MuestrasSemen
                .Where(m => m.Id == muestraSemenId)
                .Select(m => m.DonanteAnimalId)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteTipoReproduccionActivoAsync(int tipoReproduccionId)
        {
            return await _context.TiposReproduccion
                .AnyAsync(t => t.Id == tipoReproduccionId && t.Activo);
        }

        public async Task<TipoReproduccion?> ObtenerTipoReproduccionActivoPorNombreAsync(string nombre)
        {
            return await _context.TiposReproduccion
                .FirstOrDefaultAsync(t => t.Nombre == nombre && t.Activo);
        }

        public async Task<bool> ExisteResultadoReproduccionAsync(int resultadoReproduccionId)
        {
            return await _context.ResultadosReproduccion
                .AnyAsync(r => r.Id == resultadoReproduccionId);
        }

        public async Task<ResultadoReproduccion?> ObtenerResultadoReproduccionPorNombreAsync(string nombre)
        {
            return await _context.ResultadosReproduccion
                .FirstOrDefaultAsync(r => r.Nombre == nombre);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task<bool> ExisteCeloDeHembraAsync(int celoId, int hembraId)
        {
            return await _context.Celos
                .AnyAsync(c => c.Id == celoId && c.AnimalId == hembraId);
        }

        public async Task<bool> TieneNacimientosAsync(int servicioReproductivoId)
        {
            return await _context.Nacimientos
                .AnyAsync(n => n.ServicioReproductivoId == servicioReproductivoId);
        }

        public async Task<bool> SonParientesHastaTerceraGeneracionAsync(int animalId1, int animalId2)
        {
            if (animalId1 == animalId2)
            {
                return true;
            }

            var animales = await _context.Animales
                .AsNoTracking()
                .Select(a => new AnimalParentescoInfo
                {
                    Id = a.Id,
                    MadreId = a.MadreId,
                    PadreId = a.PadreId
                })
                .ToListAsync();

            HashSet<int> familiaAnimal1 = ObtenerFamiliaHastaTerceraGeneracion(animalId1, animales);
            HashSet<int> familiaAnimal2 = ObtenerFamiliaHastaTerceraGeneracion(animalId2, animales);

            return familiaAnimal1.Intersect(familiaAnimal2).Any();
        }

        private static HashSet<int> ObtenerFamiliaHastaTerceraGeneracion(
            int animalId,
            List<AnimalParentescoInfo> animales)
        {
            Dictionary<int, AnimalParentescoInfo> mapaAnimales = animales.ToDictionary(a => a.Id);

            HashSet<int> familia = new();
            Queue<(int AnimalId, int Generacion)> pendientes = new();

            familia.Add(animalId);
            pendientes.Enqueue((animalId, 0));

            while (pendientes.Count > 0)
            {
                var actual = pendientes.Dequeue();

                if (actual.Generacion == 3)
                {
                    continue;
                }

                if (!mapaAnimales.TryGetValue(actual.AnimalId, out AnimalParentescoInfo? animal))
                {
                    continue;
                }

                if (animal.MadreId.HasValue && familia.Add(animal.MadreId.Value))
                {
                    pendientes.Enqueue((animal.MadreId.Value, actual.Generacion + 1));
                }

                if (animal.PadreId.HasValue && familia.Add(animal.PadreId.Value))
                {
                    pendientes.Enqueue((animal.PadreId.Value, actual.Generacion + 1));
                }
            }

            return familia;
        }

        public async Task CrearAsync(ServicioReproductivo servicioReproductivo)
        {
            _context.ServiciosReproductivos.Add(servicioReproductivo);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(ServicioReproductivo servicioReproductivo)
        {
            _context.ServiciosReproductivos.Update(servicioReproductivo);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(ServicioReproductivo servicioReproductivo)
        {
            _context.ServiciosReproductivos.Remove(servicioReproductivo);
            await _context.SaveChangesAsync();
        }

        private class AnimalParentescoInfo
        {
            public int Id { get; set; }
            public int? MadreId { get; set; }
            public int? PadreId { get; set; }
        }
    }
}