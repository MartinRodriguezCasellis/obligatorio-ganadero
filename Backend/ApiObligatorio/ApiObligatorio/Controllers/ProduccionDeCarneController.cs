using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.ProduccionesCarne;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProduccionesCarneController : ControllerBase
    {
        private readonly ProduccionCarneService _produccionCarneService;

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        public ProduccionesCarneController(ProduccionCarneService produccionCarneService)
        {
            _produccionCarneService = produccionCarneService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProduccionCarneDetalleDto>>> GetProduccionesCarne()
        {
            return Ok(await _produccionCarneService.ObtenerTodasAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProduccionCarneDetalleDto>> GetProduccionCarne(int id)
        {
            ProduccionCarneDetalleDto? produccionCarne = await _produccionCarneService.ObtenerPorIdAsync(id);

            if (produccionCarne == null)
            {
                return NotFound("La producción de carne no existe.");
            }

            return Ok(produccionCarne);
        }

        [HttpGet("salida/{salidaAnimalId}")]
        public async Task<ActionResult<ProduccionCarneDetalleDto>> GetProduccionCarnePorSalida(int salidaAnimalId)
        {
            ProduccionCarneDetalleDto? produccionCarne = await _produccionCarneService.ObtenerPorSalidaAnimalIdAsync(salidaAnimalId);

            if (produccionCarne == null)
            {
                return NotFound("La salida indicada no tiene producción de carne registrada.");
            }

            return Ok(produccionCarne);
        }

        [HttpPost]
        public async Task<ActionResult<ProduccionCarneDetalleDto>> CrearProduccionCarne(CrearProduccionCarneDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();
            var resultado = await _produccionCarneService.CrearProduccionCarneAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetProduccionCarne),
                new { id = resultado.ProduccionCarne!.Id },
                resultado.ProduccionCarne
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProduccionCarneDetalleDto>> ActualizarProduccionCarne(int id, ActualizarProduccionCarneDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _produccionCarneService.ActualizarProduccionCarneAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.ProduccionCarne);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarProduccionCarne(int id)
        {
            var resultado = await _produccionCarneService.EliminarProduccionCarneAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}