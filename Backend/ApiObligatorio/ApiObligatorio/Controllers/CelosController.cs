using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Celos;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CelosController : ControllerBase
    {
        private readonly CeloService _celoService;

        public CelosController(CeloService celoService)
        {
            _celoService = celoService;
        }

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<CeloDetalleDto>>> GetCelos()
        {
            return Ok(await _celoService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CeloDetalleDto>> GetCelo(int id)
        {
            CeloDetalleDto? celo = await _celoService.ObtenerPorIdAsync(id);

            if (celo == null)
            {
                return NotFound("El celo no existe.");
            }

            return Ok(celo);
        }

        [HttpPost]
        public async Task<ActionResult<CeloDetalleDto>> CrearCelo(CrearCeloDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _celoService.CrearCeloAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetCelo),
                new { id = resultado.Celo!.Id },
                resultado.Celo
            );
        }

        [HttpPut("{id}/actualizar")]
        public async Task<ActionResult<CeloDetalleDto>> ActualizarCelo(int id, ActualizarCeloDto dto)
        {
            var resultado = await _celoService.ActualizarCeloAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Celo);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/editar-admin")]
        public async Task<ActionResult<CeloDetalleDto>> EditarCeloAdmin(int id, EditarCeloAdminDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _celoService.EditarCeloAdminAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Celo);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarCelo(int id)
        {
            var resultado = await _celoService.EliminarCeloAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}