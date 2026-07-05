using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.SalidasAnimal;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SalidasAnimalController : ControllerBase
    {
        private readonly SalidaAnimalService _salidaAnimalService;

        public SalidasAnimalController(SalidaAnimalService salidaAnimalService)
        {
            _salidaAnimalService = salidaAnimalService;
        }

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<SalidaAnimalDetalleDto>>> GetSalidasAnimal()
        {
            return Ok(await _salidaAnimalService.ObtenerTodasAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalidaAnimalDetalleDto>> GetSalidaAnimal(int id)
        {
            SalidaAnimalDetalleDto? salidaAnimal = await _salidaAnimalService.ObtenerPorIdAsync(id);

            if (salidaAnimal == null)
            {
                return NotFound("La salida del animal no existe.");
            }

            return Ok(salidaAnimal);
        }

        [HttpPost]
        public async Task<ActionResult<SalidaAnimalDetalleDto>> CrearSalidaAnimal(CrearSalidaAnimalDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _salidaAnimalService.CrearSalidaAnimalAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetSalidaAnimal),
                new { id = resultado.SalidaAnimal!.Id },
                resultado.SalidaAnimal
            );
        }

        [HttpPut("{id}/actualizar")]
        public async Task<ActionResult<SalidaAnimalDetalleDto>> ActualizarSalidaAnimal(
            int id,
            ActualizarSalidaAnimalDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _salidaAnimalService.ActualizarSalidaAnimalAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.SalidaAnimal);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/editar-admin")]
        public async Task<ActionResult<SalidaAnimalDetalleDto>> EditarSalidaAnimalAdmin(
            int id,
            EditarSalidaAnimalAdminDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _salidaAnimalService.EditarSalidaAnimalAdminAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.SalidaAnimal);
        }
    }
}