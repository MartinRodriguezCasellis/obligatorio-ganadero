using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.ProduccionesLeche;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProduccionesLecheController : ControllerBase
    {
        private readonly ProduccionLecheService _produccionLecheService;
        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }


        public ProduccionesLecheController(ProduccionLecheService produccionLecheService)
        {
            _produccionLecheService = produccionLecheService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProduccionLecheDetalleDto>>> GetProduccionesLeche()
        {
            return Ok(await _produccionLecheService.ObtenerTodasAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProduccionLecheDetalleDto>> GetProduccionLeche(int id)
        {
            ProduccionLecheDetalleDto? produccionLeche = await _produccionLecheService.ObtenerPorIdAsync(id);

            if (produccionLeche == null)
            {
                return NotFound("La producción de leche no existe.");
            }

            return Ok(produccionLeche);
        }

        [HttpGet("animal/{animalId}")]
        public async Task<ActionResult<List<ProduccionLecheDetalleDto>>> GetProduccionesPorAnimal(int animalId)
        {
            return Ok(await _produccionLecheService.ObtenerPorAnimalAsync(animalId));
        }

        [HttpPost]
        public async Task<ActionResult<ProduccionLecheDetalleDto>> CrearProduccionLeche(CrearProduccionLecheDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();
            var resultado = await _produccionLecheService.CrearProduccionLecheAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetProduccionLeche),
                new { id = resultado.ProduccionLeche!.Id },
                resultado.ProduccionLeche
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProduccionLecheDetalleDto>> ActualizarProduccionLeche(int id, ActualizarProduccionLecheDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _produccionLecheService.ActualizarProduccionLecheAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.ProduccionLeche);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarProduccionLeche(int id)
        {
            var resultado = await _produccionLecheService.EliminarProduccionLecheAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}