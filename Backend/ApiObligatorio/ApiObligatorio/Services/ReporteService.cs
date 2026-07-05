using ProyectoGanadero.DTOS.Reportes;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class ReporteService
    {
        private readonly ReporteRepository _reporteRepository;

        public ReporteService(ReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }

        public async Task<ReporteDashboardDto> ObtenerDashboardAsync()
        {
            return await _reporteRepository.ObtenerDashboardAsync();
        }

        public async Task<List<ReporteAnimalesPorPredioDto>> ObtenerAnimalesPorPredioAsync()
        {
            return await _reporteRepository.ObtenerAnimalesPorPredioAsync();
        }

        public async Task<List<ReporteResponsableDto>> ObtenerResponsablesInseminacionAsync()
        {
            return await _reporteRepository.ObtenerResponsablesInseminacionAsync();
        }

        public async Task<ReporteExitoInseminacionDto> ObtenerExitoInseminacionAsync(
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int? responsableId)
        {
            if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde.Value.Date > fechaHasta.Value.Date)
            {
                return new ReporteExitoInseminacionDto
                {
                    ResponsableId = responsableId,
                    Responsable = "Sin datos",
                    TotalInseminaciones = 0,
                    InseminacionesExitosas = 0,
                    PorcentajeExito = 0,
                    Detalles = new List<ReporteInseminacionDetalleDto>()
                };
            }

            return await _reporteRepository.ObtenerExitoInseminacionAsync(
                fechaDesde,
                fechaHasta,
                responsableId
            );
        }
    }
}