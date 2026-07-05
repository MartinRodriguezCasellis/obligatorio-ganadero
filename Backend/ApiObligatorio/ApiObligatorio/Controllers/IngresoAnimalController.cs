using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.IngresosAnimal;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class IngresosAnimalController : ControllerBase
    {
        private readonly IngresoAnimalService _ingresoAnimalService;

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
        public IngresosAnimalController(IngresoAnimalService ingresoAnimalService)
        {
            _ingresoAnimalService = ingresoAnimalService;
        }

        [HttpGet]
        public async Task<ActionResult<List<IngresoAnimalDetalleDto>>> GetIngresosAnimal()
        {
            return Ok(await _ingresoAnimalService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IngresoAnimalDetalleDto>> GetIngresoAnimal(int id)
        {
            IngresoAnimalDetalleDto? ingresoAnimal = await _ingresoAnimalService.ObtenerPorIdAsync(id);

            if (ingresoAnimal == null)
            {
                return NotFound("El ingreso del animal no existe.");
            }

            return Ok(ingresoAnimal);
        }

        [HttpGet("animal/{animalId}")]
        public async Task<ActionResult<IngresoAnimalDetalleDto>> GetIngresoPorAnimal(int animalId)
        {
            IngresoAnimalDetalleDto? ingresoAnimal = await _ingresoAnimalService.ObtenerPorAnimalIdAsync(animalId);

            if (ingresoAnimal == null)
            {
                return NotFound("El animal indicado no tiene ingreso registrado.");
            }

            return Ok(ingresoAnimal);
        }

        [HttpPost]
        public async Task<ActionResult<IngresoAnimalDetalleDto>> CrearIngresoAnimal(CrearIngresoAnimalDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();
            var resultado = await _ingresoAnimalService.CrearIngresoAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetIngresoAnimal),
                new { id = resultado.IngresoAnimal!.Id },
                resultado.IngresoAnimal
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IngresoAnimalDetalleDto>> ActualizarIngresoAnimal(int id, ActualizarIngresoAnimalDto dto)
        {
            var resultado = await _ingresoAnimalService.ActualizarIngresoAnimalAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.IngresoAnimal);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarIngresoAnimal(int id)
        {
            var resultado = await _ingresoAnimalService.EliminarIngresoAnimalAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}