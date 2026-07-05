using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.DTOS.Reportes;
using System.Data;

namespace ProyectoGanadero.Repositories
{
    public class ReporteRepository
    {
        private readonly AppDbContext _context;

        private const string NombreTipoInseminacion = "Inseminación Artificial";
        private const string NombreResultadoExitoso = "Exitoso";
        private const string NombreResultadoPendiente = "Pendiente";

        public ReporteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReporteDashboardDto> ObtenerDashboardAsync()
        {
            List<ReporteCeloAbiertoDto> celosAbiertos = await _context.Celos
                .Include(c => c.Animal)
                .Include(c => c.DetectadoPor)
                .Where(c => c.FechaFin == null)
                .OrderByDescending(c => c.FechaDeteccion)
                .Select(c => new ReporteCeloAbiertoDto
                {
                    Id = c.Id,
                    AnimalId = c.AnimalId,
                    NumeroCaravanaAnimal = c.Animal != null ? c.Animal.NumeroCaravana : null,
                    FechaDeteccion = c.FechaDeteccion,
                    DetectadoPor = c.DetectadoPor.Nombre + " " + c.DetectadoPor.Apellido,
                    Observacion = c.Observacion
                })
                .ToListAsync();

            List<ReporteServicioPendienteDto> serviciosPendientes = await _context.ServiciosReproductivos
                .Include(s => s.Hembra)
                .Include(s => s.Macho)
                .Include(s => s.MuestraSemen)
                .Include(s => s.TipoReproduccion)
                .Include(s => s.Responsable)
                .Include(s => s.ResultadoReproduccion)
                .Where(s => s.ResultadoReproduccion.Nombre == NombreResultadoPendiente)
                .OrderBy(s => s.Fecha)
                .Select(s => new ReporteServicioPendienteDto
                {
                    Id = s.Id,

                    HembraId = s.HembraId,
                    NumeroCaravanaHembra = s.Hembra != null ? s.Hembra.NumeroCaravana : null,

                    MachoId = s.MachoId,
                    NumeroCaravanaMacho = s.Macho != null ? s.Macho.NumeroCaravana : null,

                    MuestraSemenId = s.MuestraSemenId,
                    CodigoMuestraSemen = s.MuestraSemen != null ? s.MuestraSemen.Codigo : null,

                    TipoReproduccion = s.TipoReproduccion != null ? s.TipoReproduccion.Nombre : string.Empty,

                    Fecha = s.Fecha,

                    ResponsableId = s.ResponsableId,
                    Responsable = s.Responsable.Nombre + " " + s.Responsable.Apellido
                })
                .ToListAsync();

            List<ReportePartoAbiertoDto> partosAbiertos = await _context.ServiciosReproductivos
                .Include(s => s.Hembra)
                .Include(s => s.Macho)
                .Include(s => s.MuestraSemen)
                .Include(s => s.Responsable)
                .Include(s => s.ResultadoReproduccion)
                .Where(s =>
                    s.ResultadoReproduccion.Nombre == NombreResultadoExitoso &&
                    !s.PartoCerrado
                )
                .OrderBy(s => s.Fecha)
                .Select(s => new ReportePartoAbiertoDto
                {
                    Id = s.Id,

                    HembraId = s.HembraId,
                    NumeroCaravanaHembra = s.Hembra != null ? s.Hembra.NumeroCaravana : null,

                    MachoId = s.MachoId,
                    NumeroCaravanaMacho = s.Macho != null ? s.Macho.NumeroCaravana : null,

                    MuestraSemenId = s.MuestraSemenId,
                    CodigoMuestraSemen = s.MuestraSemen != null ? s.MuestraSemen.Codigo : null,

                    FechaServicio = s.Fecha,
                    FechaConfirmacion = s.FechaConfirmacion,

                    ResponsableId = s.ResponsableId,
                    Responsable = s.Responsable.Nombre + " " + s.Responsable.Apellido,

                    Observacion = s.Observacion
                })
                .ToListAsync();

            return new ReporteDashboardDto
            {
                AnimalesActivos = await _context.Animales.CountAsync(a => a.Activo),
                PrediosActivos = await _context.Predios.CountAsync(p => p.Activo),

                ServiciosReproductivos = await _context.ServiciosReproductivos.CountAsync(),
                ServiciosReproductivosAbiertos = await _context.ServiciosReproductivos.CountAsync(s => !s.PartoCerrado),
                ServiciosReproductivosCerrados = await _context.ServiciosReproductivos.CountAsync(s => s.PartoCerrado),

                ServiciosPendientesCantidad = serviciosPendientes.Count,
                PartosAbiertosCantidad = partosAbiertos.Count,

                CelosRegistrados = await _context.Celos.CountAsync(),
                CelosAbiertosCantidad = celosAbiertos.Count,

                Nacimientos = await _context.Nacimientos.CountAsync(),

                ProduccionesLecheRegistradas = await _context.ProduccionesLeche.CountAsync(),
                ProduccionLecheTotal = await _context.ProduccionesLeche.SumAsync(p => (decimal?)p.CantidadDeLitros) ?? 0,

                ProduccionesCarneRegistradas = await _context.ProduccionesCarne.CountAsync(),
                ProduccionCarneTotal = await _context.ProduccionesCarne.SumAsync(p => (decimal?)p.KilosCarneObtenidos) ?? 0,

                SalidasAnimal = await _context.SalidasAnimal.CountAsync(),

                MuestrasSemenDisponibles = await _context.MuestrasSemen.SumAsync(m => (int?)m.CantidadDisponible) ?? 0,
                MuestrasSemenBajoStock = await _context.MuestrasSemen.CountAsync(m => m.CantidadDisponible > 0 && m.CantidadDisponible <= 2),

                UsuariosActivos = await _context.Usuarios.CountAsync(u => u.Activo),

                CelosAbiertos = celosAbiertos,
                ServiciosPendientes = serviciosPendientes,
                PartosAbiertos = partosAbiertos
            };
        }

        public async Task<List<ReporteAnimalesPorPredioDto>> ObtenerAnimalesPorPredioAsync()
        {
            List<ReporteAnimalesPorPredioDto> reporte = new();

            var connection = _context.Database.GetDbConnection();
            bool cerrarConexion = connection.State != ConnectionState.Open;

            try
            {
                if (cerrarConexion)
                {
                    await connection.OpenAsync();
                }

                using var command = connection.CreateCommand();
                command.CommandText = "CALL sp_reporte_animales_por_predio();";
                command.CommandType = CommandType.Text;

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    reporte.Add(new ReporteAnimalesPorPredioDto
                    {
                        PredioId = LeerInt(reader.GetValue(0)),
                        Predio = LeerString(reader.GetValue(1)),
                        CantidadAnimalesActivos = LeerInt(reader.GetValue(2))
                    });
                }

                return reporte;
            }
            finally
            {
                if (cerrarConexion)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<List<ReporteResponsableDto>> ObtenerResponsablesInseminacionAsync()
        {
            return await _context.ServiciosReproductivos
                .Include(s => s.Responsable)
                .Include(s => s.TipoReproduccion)
                .Where(s => s.TipoReproduccion.Nombre == NombreTipoInseminacion)
                .Select(s => new ReporteResponsableDto
                {
                    Id = s.ResponsableId,
                    NombreCompleto = s.Responsable.Nombre + " " + s.Responsable.Apellido
                })
                .Distinct()
                .OrderBy(r => r.NombreCompleto)
                .ToListAsync();
        }

        public async Task<ReporteExitoInseminacionDto> ObtenerExitoInseminacionAsync(
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int? responsableId)
        {
            var query = _context.ServiciosReproductivos
                .Include(s => s.Responsable)
                .Include(s => s.Hembra)
                .Include(s => s.Macho)
                .Include(s => s.MuestraSemen)
                .Include(s => s.TipoReproduccion)
                .Include(s => s.ResultadoReproduccion)
                .Where(s => s.TipoReproduccion.Nombre == NombreTipoInseminacion);

            if (fechaDesde.HasValue)
            {
                query = query.Where(s => s.Fecha.Date >= fechaDesde.Value.Date);
            }

            if (fechaHasta.HasValue)
            {
                query = query.Where(s => s.Fecha.Date <= fechaHasta.Value.Date);
            }

            if (responsableId.HasValue)
            {
                query = query.Where(s => s.ResponsableId == responsableId.Value);
            }

            var servicios = await query
                .OrderByDescending(s => s.Fecha)
                .ToListAsync();

            int totalConfirmadas = servicios.Count(s =>
                s.ResultadoReproduccion.Nombre != NombreResultadoPendiente
            );

            int exitosas = servicios.Count(s =>
                s.ResultadoReproduccion.Nombre == NombreResultadoExitoso
            );

            string responsable = "Todos";

            if (responsableId.HasValue && servicios.Any())
            {
                var primerServicio = servicios.First();
                responsable = $"{primerServicio.Responsable.Nombre} {primerServicio.Responsable.Apellido}";
            }

            return new ReporteExitoInseminacionDto
            {
                ResponsableId = responsableId,
                Responsable = responsable,
                TotalInseminaciones = totalConfirmadas,
                InseminacionesExitosas = exitosas,
                PorcentajeExito = totalConfirmadas == 0
                    ? 0
                    : Math.Round((decimal)exitosas * 100 / totalConfirmadas, 2),

                Detalles = servicios.Select(s => new ReporteInseminacionDetalleDto
                {
                    ServicioReproductivoId = s.Id,
                    Fecha = s.Fecha,

                    ResponsableId = s.ResponsableId,
                    Responsable = $"{s.Responsable.Nombre} {s.Responsable.Apellido}",

                    HembraId = s.HembraId,
                    NumeroCaravanaHembra = s.Hembra.NumeroCaravana,

                    MachoId = s.MachoId,
                    NumeroCaravanaMacho = s.Macho != null ? s.Macho.NumeroCaravana : null,

                    MuestraSemenId = s.MuestraSemenId,
                    CodigoMuestraSemen = s.MuestraSemen != null ? s.MuestraSemen.Codigo : null,

                    TipoReproduccion = s.TipoReproduccion.Nombre,
                    Resultado = s.ResultadoReproduccion.Nombre,

                    FechaConfirmacion = s.FechaConfirmacion,

                    EsExitosa = s.ResultadoReproduccion.Nombre == NombreResultadoExitoso,

                    Observacion = s.Observacion
                }).ToList()
            };
        }

        private static int LeerInt(object valor)
        {
            return valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
        }

        private static string LeerString(object valor)
        {
            return valor == DBNull.Value ? string.Empty : Convert.ToString(valor) ?? string.Empty;
        }
    }
}