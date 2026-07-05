using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.TiposReproduccion;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TiposReproduccionController : ControllerBase
    {
        private readonly TipoReproduccionService _tipoReproduccionService;

        public TiposReproduccionController(TipoReproduccionService tipoReproduccionService)
        {
            _tipoReproduccionService = tipoReproduccionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TipoReproduccionDetalleDto>>> GetTiposReproduccion()
        {
            return Ok(await _tipoReproduccionService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoReproduccionDetalleDto>> GetTipoReproduccion(int id)
        {
            TipoReproduccionDetalleDto? tipoReproduccion = await _tipoReproduccionService.ObtenerPorIdAsync(id);

            if (tipoReproduccion == null)
            {
                return NotFound("El tipo de reproducción no existe.");
            }

            return Ok(tipoReproduccion);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TipoReproduccionDetalleDto>> CrearTipoReproduccion(CrearTipoReproduccionDto dto)
        {
            var resultado = await _tipoReproduccionService.CrearTipoReproduccionAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetTipoReproduccion),
                new { id = resultado.TipoReproduccion!.Id },
                resultado.TipoReproduccion
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<TipoReproduccionDetalleDto>> ActualizarTipoReproduccion(int id, ActualizarTipoReproduccionDto dto)
        {
            var resultado = await _tipoReproduccionService.ActualizarTipoReproduccionAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.TipoReproduccion);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarTipoReproduccion(int id)
        {
            var resultado = await _tipoReproduccionService.EliminarTipoReproduccionAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}