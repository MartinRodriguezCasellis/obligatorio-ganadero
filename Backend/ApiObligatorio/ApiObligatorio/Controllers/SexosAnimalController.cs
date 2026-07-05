using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.SexosAnimal;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SexosAnimalController : ControllerBase
    {
        private readonly SexoAnimalService _sexoAnimalService;

        public SexosAnimalController(SexoAnimalService sexoAnimalService)
        {
            _sexoAnimalService = sexoAnimalService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SexoAnimalDetalleDto>>> GetSexosAnimal()
        {
            return Ok(await _sexoAnimalService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SexoAnimalDetalleDto>> GetSexoAnimal(int id)
        {
            SexoAnimalDetalleDto? sexoAnimal = await _sexoAnimalService.ObtenerPorIdAsync(id);

            if (sexoAnimal == null)
            {
                return NotFound("El sexo animal no existe.");
            }

            return Ok(sexoAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<SexoAnimalDetalleDto>> CrearSexoAnimal(CrearSexoAnimalDto dto)
        {
            var resultado = await _sexoAnimalService.CrearSexoAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetSexoAnimal),
                new { id = resultado.SexoAnimal!.Id },
                resultado.SexoAnimal
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<SexoAnimalDetalleDto>> ActualizarSexoAnimal(int id, ActualizarSexoAnimalDto dto)
        {
            var resultado = await _sexoAnimalService.ActualizarSexoAnimalAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.SexoAnimal);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarSexoAnimal(int id)
        {
            var resultado = await _sexoAnimalService.EliminarSexoAnimalAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}