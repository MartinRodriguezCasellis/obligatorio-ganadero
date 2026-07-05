using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Animales;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AnimalesController : ControllerBase
    {
        private readonly AnimalService _animalService;

        public AnimalesController(AnimalService animalService)
        {
            _animalService = animalService;
        }

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<AnimalDetalleDto>>> GetAnimales()
        {
            return Ok(await _animalService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AnimalDetalleDto>> GetAnimal(int id)
        {
            AnimalDetalleDto? animal = await _animalService.ObtenerPorIdAsync(id);

            if (animal == null)
            {
                return NotFound("El animal no existe.");
            }

            return Ok(animal);
        }

        [HttpPost]
        public async Task<ActionResult<AnimalDetalleDto>> CrearAnimal(CrearAnimalDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _animalService.CrearAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetAnimal),
                new { id = resultado.Animal!.Id },
                resultado.Animal
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/editar-admin")]
        public async Task<ActionResult<AnimalDetalleDto>> EditarAnimalAdmin(int id, EditarAnimalAdminDto dto)
        {
            var resultado = await _animalService.EditarAnimalAdminAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Animal);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarAnimal(int id)
        {
            var resultado = await _animalService.EliminarAnimalAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }

        [HttpGet("{id}/detalle")]
        public async Task<ActionResult<AnimalDetalleCompletoDto>> GetDetalleAnimal(int id)
        {
            AnimalDetalleCompletoDto? animal = await _animalService.ObtenerDetalleCompletoAsync(id);

            if (animal == null)
            {
                return NotFound("El animal no existe.");
            }

            return Ok(animal);
        }
    }
}