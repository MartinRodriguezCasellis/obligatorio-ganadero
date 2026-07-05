using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.MovimientosPredio;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosPredioController : ControllerBase
    {
        private readonly MovimientoPredioService _movimientoPredioService;
        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
        public MovimientosPredioController(MovimientoPredioService movimientoPredioService)
        {
            _movimientoPredioService = movimientoPredioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MovimientoPredioDetalleDto>>> GetMovimientosPredio()
        {
            return Ok(await _movimientoPredioService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovimientoPredioDetalleDto>> GetMovimientoPredio(int id)
        {
            MovimientoPredioDetalleDto? movimientoPredio = await _movimientoPredioService.ObtenerPorIdAsync(id);

            if (movimientoPredio == null)
            {
                return NotFound("El movimiento de predio no existe.");
            }

            return Ok(movimientoPredio);
        }

        [HttpPost("mover")]
        public async Task<ActionResult<MovimientoPredioDetalleDto>> MoverAnimal(MoverAnimalDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();
            var resultado = await _movimientoPredioService.MoverAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.MovimientoPredio);
        }
    }
}