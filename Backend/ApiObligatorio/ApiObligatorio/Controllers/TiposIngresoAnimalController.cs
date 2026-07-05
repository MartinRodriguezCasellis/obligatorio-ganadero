using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.TiposIngresoAnimal;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TiposIngresoAnimalController : ControllerBase
    {
        private readonly TipoIngresoAnimalService _tipoIngresoAnimalService;

        public TiposIngresoAnimalController(TipoIngresoAnimalService tipoIngresoAnimalService)
        {
            _tipoIngresoAnimalService = tipoIngresoAnimalService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TipoIngresoAnimalDetalleDto>>> GetTiposIngresoAnimal()
        {
            return Ok(await _tipoIngresoAnimalService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoIngresoAnimalDetalleDto>> GetTipoIngresoAnimal(int id)
        {
            TipoIngresoAnimalDetalleDto? tipoIngresoAnimal = await _tipoIngresoAnimalService.ObtenerPorIdAsync(id);

            if (tipoIngresoAnimal == null)
            {
                return NotFound("El tipo de ingreso no existe.");
            }

            return Ok(tipoIngresoAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TipoIngresoAnimalDetalleDto>> CrearTipoIngresoAnimal(CrearTipoIngresoAnimalDto dto)
        {
            var resultado = await _tipoIngresoAnimalService.CrearTipoIngresoAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetTipoIngresoAnimal),
                new { id = resultado.TipoIngresoAnimal!.Id },
                resultado.TipoIngresoAnimal
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<TipoIngresoAnimalDetalleDto>> ActualizarTipoIngresoAnimal(int id, ActualizarTipoIngresoAnimalDto dto)
        {
            var resultado = await _tipoIngresoAnimalService.ActualizarTipoIngresoAnimalAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.TipoIngresoAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarTipoIngresoAnimal(int id)
        {
            var resultado = await _tipoIngresoAnimalService.EliminarTipoIngresoAnimalAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}