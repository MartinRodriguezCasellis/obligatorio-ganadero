using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class AnimalRepository
    {
        private readonly AppDbContext _context;

        public AnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Animal>> ObtenerTodosAsync()
        {
            return await _context.Animales
                .Include(a => a.Raza)
                .Include(a => a.SexoAnimal)
                .Include(a => a.Padre)
                .Include(a => a.Madre)
                .OrderBy(a => a.NumeroCaravana)
                .ToListAsync();
        }

        public async Task<Animal?> ObtenerPorIdAsync(int id)
        {
            return await _context.Animales
                .Include(a => a.Raza)
                .Include(a => a.SexoAnimal)
                .Include(a => a.Padre)
                .Include(a => a.Madre)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> CaravanaDisponibleAsync(int numeroCaravana)
        {
            int disponible = await _context.Database
                .SqlQueryRaw<int>("SELECT CAST(fn_caravana_disponible({0}) AS SIGNED) AS Value", numeroCaravana)
                .SingleAsync();

            return disponible == 1;
        }

        public async Task<bool> CaravanaDisponibleParaAnimalAsync(int numeroCaravana, int animalIdActual)
        {
            return !await _context.Animales
                .AnyAsync(a =>
                    a.Activo &&
                    a.NumeroCaravana == numeroCaravana &&
                    a.Id != animalIdActual
                );
        }

        public async Task<string?> ObtenerPredioActualAsync(int animalId)
        {
            return await _context.Database
                .SqlQueryRaw<string?>("SELECT fn_predio_actual_animal({0}) AS Value", animalId)
                .SingleOrDefaultAsync();
        }

        public async Task<int?> ObtenerEdadCalculadaAsync(int animalId)
        {
            return await _context.Database
                .SqlQueryRaw<int?>("SELECT fn_edad_animal({0}) AS Value", animalId)
                .SingleOrDefaultAsync();
        }

        public async Task<decimal> ObtenerTotalLitrosAsync(int animalId)
        {
            return await _context.Database
                .SqlQueryRaw<decimal>("SELECT CAST(fn_total_litros_animal({0}) AS DECIMAL(10,2)) AS Value", animalId)
                .SingleAsync();
        }

        public async Task<bool> ExisteRazaAsync(int razaId)
        {
            return await _context.Razas.AnyAsync(r => r.Id == razaId);
        }

        public async Task<bool> ExisteSexoAnimalAsync(int sexoAnimalId)
        {
            return await _context.SexosAnimal.AnyAsync(s => s.Id == sexoAnimalId);
        }

        public async Task<bool> ExisteAnimalAsync(int animalId)
        {
            return await _context.Animales.AnyAsync(a => a.Id == animalId);
        }

        public async Task<bool> AnimalEsMachoAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.SexoAnimal.Nombre.ToLower() == "macho"
                );
        }

        public async Task<bool> AnimalEsHembraAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.SexoAnimal.Nombre.ToLower() == "hembra"
                );
        }

        public async Task<bool> ExistePredioActivoAsync(int predioId)
        {
            return await _context.Predios.AnyAsync(p => p.Id == predioId && p.Activo);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios.AnyAsync(u => u.Id == usuarioId && u.Activo);
        }

        public async Task<TipoIngresoAnimal?> ObtenerTipoIngresoAnimalActivoPorIdAsync(int tipoIngresoAnimalId)
        {
            return await _context.TiposIngresoAnimal
                .FirstOrDefaultAsync(t => t.Id == tipoIngresoAnimalId && t.Activo);
        }

        public async Task CrearAnimalConMovimientoInicialEIngresoAsync(
            Animal animal,
            MovimientoPredio movimientoInicial,
            IngresoAnimal ingresoAnimal)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Animales.Add(animal);
                await _context.SaveChangesAsync();

                movimientoInicial.AnimalId = animal.Id;
                ingresoAnimal.AnimalId = animal.Id;

                _context.MovimientosPredio.Add(movimientoInicial);
                _context.IngresosAnimal.Add(ingresoAnimal);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ActualizarAsync(Animal animal)
        {
            _context.Animales.Update(animal);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Animal animal)
        {
            animal.Activo = false;
            _context.Animales.Update(animal);
            await _context.SaveChangesAsync();
        }

        public async Task<Animal?> ObtenerDetalleCompletoPorIdAsync(int id)
        {
            return await _context.Animales
                .AsSplitQuery()
                .Include(a => a.Raza)
                    .ThenInclude(r => r.Especie)
                .Include(a => a.SexoAnimal)
                .Include(a => a.Padre)
                .Include(a => a.Madre)

                .Include(a => a.IngresoAnimal)
                    .ThenInclude(i => i.TipoIngresoAnimal)
                .Include(a => a.IngresoAnimal)
                    .ThenInclude(i => i.RegistradoPor)

                .Include(a => a.MovimientosPredio)
                    .ThenInclude(m => m.Predio)
                .Include(a => a.MovimientosPredio)
                    .ThenInclude(m => m.RegistradoPor)

                .Include(a => a.SalidaAnimal)
                    .ThenInclude(s => s.TipoSalidaAnimal)
                .Include(a => a.SalidaAnimal)
                    .ThenInclude(s => s.RegistradoPor)
                .Include(a => a.SalidaAnimal)
                    .ThenInclude(s => s.ProduccionCarne)
                        .ThenInclude(pc => pc.RegistradoPor)

                .Include(a => a.ProduccionesLeche)
                    .ThenInclude(p => p.RegistradoPor)

                .Include(a => a.Celos)
                    .ThenInclude(c => c.DetectadoPor)
                .Include(a => a.Celos)
                    .ThenInclude(c => c.RegistradoPor)

                .Include(a => a.ServiciosComoHembra)
                    .ThenInclude(s => s.Macho)
                .Include(a => a.ServiciosComoHembra)
                    .ThenInclude(s => s.MuestraSemen)
                .Include(a => a.ServiciosComoHembra)
                    .ThenInclude(s => s.TipoReproduccion)
                .Include(a => a.ServiciosComoHembra)
                    .ThenInclude(s => s.ResultadoReproduccion)
                .Include(a => a.ServiciosComoHembra)
                    .ThenInclude(s => s.Responsable)

                .Include(a => a.ServiciosComoMacho)
                    .ThenInclude(s => s.Hembra)
                .Include(a => a.ServiciosComoMacho)
                    .ThenInclude(s => s.MuestraSemen)
                .Include(a => a.ServiciosComoMacho)
                    .ThenInclude(s => s.TipoReproduccion)
                .Include(a => a.ServiciosComoMacho)
                    .ThenInclude(s => s.ResultadoReproduccion)
                .Include(a => a.ServiciosComoMacho)
                    .ThenInclude(s => s.Responsable)

                .Include(a => a.NacimientoComoCria)
                    .ThenInclude(n => n.AsistidoPor)
                .Include(a => a.NacimientoComoCria)
                    .ThenInclude(n => n.RegistradoPor)

                .Include(a => a.HijosComoMadre)
                .Include(a => a.HijosComoPadre)

                .Include(a => a.MuestrasSemenDonadas)
                    .ThenInclude(m => m.Raza)
                .Include(a => a.MuestrasSemenDonadas)
                    .ThenInclude(m => m.RegistradoPor)
                .Include(a => a.MuestrasSemenDonadas)
                    .ThenInclude(m => m.ServiciosReproductivos)

                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}