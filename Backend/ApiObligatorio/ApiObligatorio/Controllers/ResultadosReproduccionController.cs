using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.ResultadosReproduccion;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ResultadosReproduccionController : ControllerBase
    {
        private readonly ResultadoReproduccionService _resultadoReproduccionService;

        public ResultadosReproduccionController(ResultadoReproduccionService resultadoReproduccionService)
        {
            _resultadoReproduccionService = resultadoReproduccionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ResultadoReproduccionDetalleDto>>> GetResultadosReproduccion()
        {
            return Ok(await _resultadoReproduccionService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoReproduccionDetalleDto>> GetResultadoReproduccion(int id)
        {
            ResultadoReproduccionDetalleDto? resultadoReproduccion = await _resultadoReproduccionService.ObtenerPorIdAsync(id);

            if (resultadoReproduccion == null)
            {
                return NotFound("El resultado de reproducción no existe.");
            }

            return Ok(resultadoReproduccion);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResultadoReproduccionDetalleDto>> CrearResultadoReproduccion(CrearResultadoReproduccionDto dto)
        {
            var resultado = await _resultadoReproduccionService.CrearResultadoReproduccionAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetResultadoReproduccion),
                new { id = resultado.ResultadoReproduccion!.Id },
                resultado.ResultadoReproduccion
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoReproduccionDetalleDto>> ActualizarResultadoReproduccion(int id, ActualizarResultadoReproduccionDto dto)
        {
            var resultado = await _resultadoReproduccionService.ActualizarResultadoReproduccionAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.ResultadoReproduccion);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarResultadoReproduccion(int id)
        {
            var resultado = await _resultadoReproduccionService.EliminarResultadoReproduccionAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}