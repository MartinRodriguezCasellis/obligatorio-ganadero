using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Nacimientos;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NacimientosController : ControllerBase
    {
        private readonly NacimientoService _nacimientoService;

        public NacimientosController(NacimientoService nacimientoService)
        {
            _nacimientoService = nacimientoService;
        }

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<NacimientoDetalleDto>>> GetNacimientos()
        {
            return Ok(await _nacimientoService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NacimientoDetalleDto>> GetNacimiento(int id)
        {
            NacimientoDetalleDto? nacimiento = await _nacimientoService.ObtenerPorIdAsync(id);

            if (nacimiento == null)
            {
                return NotFound("El nacimiento no existe.");
            }

            return Ok(nacimiento);
        }

        [HttpPost]
        public async Task<ActionResult<NacimientoDetalleDto>> CrearNacimiento(CrearNacimientoDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _nacimientoService.CrearNacimientoAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetNacimiento),
                new { id = resultado.Nacimiento!.Id },
                resultado.Nacimiento
            );
        }

        [HttpPut("{id}/actualizar")]
        public async Task<ActionResult<NacimientoDetalleDto>> ActualizarNacimiento(
            int id,
            ActualizarNacimientoDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _nacimientoService.ActualizarNacimientoAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Nacimiento);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/editar-admin")]
        public async Task<ActionResult<NacimientoDetalleDto>> EditarNacimientoAdmin(
            int id,
            EditarNacimientoAdminDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _nacimientoService.EditarNacimientoAdminAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Nacimiento);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarNacimiento(int id)
        {
            var resultado = await _nacimientoService.EliminarNacimientoAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}