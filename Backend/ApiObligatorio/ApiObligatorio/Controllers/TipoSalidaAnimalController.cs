using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.TiposSalidaAnimal;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TiposSalidaAnimalController : ControllerBase
    {
        private readonly TipoSalidaAnimalService _tipoSalidaAnimalService;

        public TiposSalidaAnimalController(TipoSalidaAnimalService tipoSalidaAnimalService)
        {
            _tipoSalidaAnimalService = tipoSalidaAnimalService;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<TipoSalidaAnimalDetalleDto>>> GetTiposSalidaAnimal()
        {
            return Ok(await _tipoSalidaAnimalService.ObtenerTodosAsync());
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoSalidaAnimalDetalleDto>> GetTipoSalidaAnimal(int id)
        {
            TipoSalidaAnimalDetalleDto? tipoSalidaAnimal = await _tipoSalidaAnimalService.ObtenerPorIdAsync(id);

            if (tipoSalidaAnimal == null)
            {
                return NotFound("El tipo de salida no existe.");
            }

            return Ok(tipoSalidaAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TipoSalidaAnimalDetalleDto>> CrearTipoSalidaAnimal(CrearTipoSalidaAnimalDto dto)
        {
            var resultado = await _tipoSalidaAnimalService.CrearTipoSalidaAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetTipoSalidaAnimal),
                new { id = resultado.TipoSalidaAnimal!.Id },
                resultado.TipoSalidaAnimal
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<TipoSalidaAnimalDetalleDto>> ActualizarTipoSalidaAnimal(int id, ActualizarTipoSalidaAnimalDto dto)
        {
            var resultado = await _tipoSalidaAnimalService.ActualizarTipoSalidaAnimalAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.TipoSalidaAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarTipoSalidaAnimal(int id)
        {
            var resultado = await _tipoSalidaAnimalService.EliminarTipoSalidaAnimalAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}