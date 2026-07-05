using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Predios;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PrediosController : ControllerBase
    {
        private readonly PredioService _predioService;

        public PrediosController(PredioService predioService)
        {
            _predioService = predioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PredioDetalleDto>>> GetPredios()
        {
            return Ok(await _predioService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PredioDetalleDto>> GetPredio(int id)
        {
            PredioDetalleDto? predio = await _predioService.ObtenerPorIdAsync(id);

            if (predio == null)
            {
                return NotFound("El predio no existe.");
            }

            return Ok(predio);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<PredioDetalleDto>> CrearPredio(CrearPredioDto dto)
        {
            var resultado = await _predioService.CrearPredioAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetPredio),
                new { id = resultado.Predio!.Id },
                resultado.Predio
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<PredioDetalleDto>> ActualizarPredio(int id, ActualizarPredioDto dto)
        {
            var resultado = await _predioService.ActualizarPredioAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Predio);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarPredio(int id)
        {
            var resultado = await _predioService.EliminarPredioAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}