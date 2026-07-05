using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.MuestrasSemen;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MuestrasSemenController : ControllerBase
    {
        private readonly MuestraSemenService _muestraSemenService;
        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
        public MuestrasSemenController(MuestraSemenService muestraSemenService)
        {
            _muestraSemenService = muestraSemenService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MuestraSemenDetalleDto>>> GetMuestrasSemen()
        {
            return Ok(await _muestraSemenService.ObtenerTodasAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MuestraSemenDetalleDto>> GetMuestraSemen(int id)
        {
            MuestraSemenDetalleDto? muestraSemen = await _muestraSemenService.ObtenerPorIdAsync(id);

            if (muestraSemen == null)
            {
                return NotFound("La muestra de semen no existe.");
            }

            return Ok(muestraSemen);
        }

        [HttpPost]
        public async Task<ActionResult<MuestraSemenDetalleDto>> CrearMuestraSemen(CrearMuestraSemenDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();
            var resultado = await _muestraSemenService.CrearMuestraSemenAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetMuestraSemen),
                new { id = resultado.MuestraSemen!.Id },
                resultado.MuestraSemen
            );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MuestraSemenDetalleDto>> ActualizarMuestraSemen(int id, ActualizarMuestraSemenDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _muestraSemenService.ActualizarMuestraSemenAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.MuestraSemen);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarMuestraSemen(int id)
        {
            var resultado = await _muestraSemenService.EliminarMuestraSemenAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}