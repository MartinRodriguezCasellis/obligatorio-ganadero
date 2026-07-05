using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Reportes;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly ReporteService _reporteService;

        public ReportesController(ReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<ReporteDashboardDto>> GetDashboard()
        {
            return Ok(await _reporteService.ObtenerDashboardAsync());
        }

        [HttpGet("animales-por-predio")]
        public async Task<ActionResult<List<ReporteAnimalesPorPredioDto>>> GetAnimalesPorPredio()
        {
            return Ok(await _reporteService.ObtenerAnimalesPorPredioAsync());
        }

        [HttpGet("responsables-inseminacion")]
        public async Task<ActionResult<List<ReporteResponsableDto>>> GetResponsablesInseminacion()
        {
            return Ok(await _reporteService.ObtenerResponsablesInseminacionAsync());
        }

        [HttpGet("exito-inseminacion")]
        public async Task<ActionResult<ReporteExitoInseminacionDto>> GetExitoInseminacion(
            [FromQuery] DateTime? fechaDesde,
            [FromQuery] DateTime? fechaHasta,
            [FromQuery] int? responsableId)
        {
            return Ok(await _reporteService.ObtenerExitoInseminacionAsync(
                fechaDesde,
                fechaHasta,
                responsableId
            ));
        }
    }
}