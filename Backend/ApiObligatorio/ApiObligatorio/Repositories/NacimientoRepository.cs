using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class NacimientoRepository
    {
        private readonly AppDbContext _context;

        private const string NombreResultadoExitoso = "Exitoso";

        public NacimientoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Nacimiento>> ObtenerTodosAsync()
        {
            return await _context.Nacimientos
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Raza)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.SexoAnimal)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Madre)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Padre)
                .Include(n => n.ServicioReproductivo)
                .Include(n => n.AsistidoPor)
                .Include(n => n.RegistradoPor)
                .OrderByDescending(n => n.FechaRegistro)
                .ToListAsync();
        }

        public async Task<Nacimiento?> ObtenerPorIdAsync(int id)
        {
            return await _context.Nacimientos
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Raza)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.SexoAnimal)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Madre)
                .Include(n => n.Cria)
                    .ThenInclude(a => a.Padre)
                .Include(n => n.ServicioReproductivo)
                .Include(n => n.AsistidoPor)
                .Include(n => n.RegistradoPor)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<ServicioReproductivo?> ObtenerServicioReproductivoAsync(int servicioReproductivoId)
        {
            return await _context.ServiciosReproductivos
                .Include(s => s.MuestraSemen)
                .FirstOrDefaultAsync(s => s.Id == servicioReproductivoId);
        }

        public async Task<TipoIngresoAnimal?> ObtenerTipoIngresoNacimientoAsync()
        {
            return await _context.TiposIngresoAnimal
                .FirstOrDefaultAsync(t => t.Nombre.ToLower() == "nacimiento" && t.Activo);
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

        public async Task<bool> ExisteRazaActivaAsync(int razaId)
        {
            return await _context.Razas
                .AnyAsync(r => r.Id == razaId && r.Activo);
        }

        public async Task<bool> ExisteSexoAnimalAsync(int sexoAnimalId)
        {
            return await _context.SexosAnimal
                .AnyAsync(s => s.Id == sexoAnimalId);
        }

        public async Task<bool> ExistePredioActivoAsync(int predioId)
        {
            return await _context.Predios
                .AnyAsync(p => p.Id == predioId && p.Activo);
        }

        public async Task<bool> ExisteUsuarioActivoAsync(int usuarioId)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);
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

        public async Task<bool> AnimalEsMachoAsync(int animalId)
        {
            return await _context.Animales
                .Include(a => a.SexoAnimal)
                .AnyAsync(a =>
                    a.Id == animalId &&
                    a.SexoAnimal.Nombre.ToLower() == "macho"
                );
        }

        public async Task CrearNacimientoConCriaEIngresoAsync(
            Animal cria,
            MovimientoPredio movimientoInicial,
            IngresoAnimal ingresoAnimal,
            Nacimiento nacimiento,
            bool cerrarParto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Animales.Add(cria);
                await _context.SaveChangesAsync();

                movimientoInicial.AnimalId = cria.Id;
                ingresoAnimal.AnimalId = cria.Id;
                nacimiento.CriaId = cria.Id;

                _context.MovimientosPredio.Add(movimientoInicial);
                _context.IngresosAnimal.Add(ingresoAnimal);
                _context.Nacimientos.Add(nacimiento);

                if (nacimiento.ServicioReproductivoId.HasValue)
                {
                    ServicioReproductivo? servicio = await _context.ServiciosReproductivos
                        .FirstOrDefaultAsync(s => s.Id == nacimiento.ServicioReproductivoId.Value);

                    if (servicio == null)
                    {
                        throw new Exception("El servicio reproductivo indicado no existe.");
                    }

                    ResultadoReproduccion? resultadoExitoso = await _context.ResultadosReproduccion
                        .FirstOrDefaultAsync(r => r.Nombre == NombreResultadoExitoso);

                    if (resultadoExitoso == null)
                    {
                        throw new Exception("Debe existir un resultado de reproducción llamado Exitoso.");
                    }

                    servicio.ResultadoReproduccionId = resultadoExitoso.Id;

                    if (cerrarParto)
                    {
                        servicio.PartoCerrado = true;
                    }
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ActualizarAsync(Nacimiento nacimiento)
        {
            _context.Nacimientos.Update(nacimiento);

            if (nacimiento.Cria != null)
            {
                _context.Animales.Update(nacimiento.Cria);
            }

            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Nacimiento nacimiento)
        {
            _context.Nacimientos.Remove(nacimiento);
            await _context.SaveChangesAsync();
        }
    }
}