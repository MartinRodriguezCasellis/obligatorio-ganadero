using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.Dtos.Razas;
using ProyectoGanadero.DTOs.Razas;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RazasController : ControllerBase
    {
        private readonly RazaService _razaService;

        public RazasController(RazaService razaService)
        {
            _razaService = razaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RazaDetalleDto>>> GetRazas()
        {
            return Ok(await _razaService.ObtenerTodasAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RazaDetalleDto>> GetRaza(int id)
        {
            RazaDetalleDto? raza = await _razaService.ObtenerPorIdAsync(id);

            if (raza == null)
            {
                return NotFound("La raza no existe.");
            }

            return Ok(raza);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<RazaDetalleDto>> CrearRaza(CrearRazaDto dto)
        {
            var resultado = await _razaService.CrearRazaAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetRaza),
                new { id = resultado.Raza!.Id },
                resultado.Raza
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RazaDetalleDto>> ActualizarRaza(int id, ActualizarRazaDto dto)
        {
            var resultado = await _razaService.ActualizarRazaAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Raza);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarRaza(int id)
        {
            var resultado = await _razaService.EliminarRazaAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}