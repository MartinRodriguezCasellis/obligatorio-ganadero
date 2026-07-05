using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.ServiciosReproductivos;
using ProyectoGanadero.Services;
using System.Security.Claims;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ServiciosReproductivosController : ControllerBase
    {
        private readonly ServicioReproductivoService _servicioReproductivoService;

        public ServiciosReproductivosController(ServicioReproductivoService servicioReproductivoService)
        {
            _servicioReproductivoService = servicioReproductivoService;
        }

        private int ObtenerUsuarioId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public async Task<ActionResult<List<ServicioReproductivoDetalleDto>>> GetServiciosReproductivos()
        {
            return Ok(await _servicioReproductivoService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServicioReproductivoDetalleDto>> GetServicioReproductivo(int id)
        {
            ServicioReproductivoDetalleDto? servicio = await _servicioReproductivoService.ObtenerPorIdAsync(id);

            if (servicio == null)
            {
                return NotFound("El servicio reproductivo no existe.");
            }

            return Ok(servicio);
        }

        [HttpPost]
        public async Task<ActionResult<ServicioReproductivoDetalleDto>> CrearServicioReproductivo(CrearServicioReproductivoDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _servicioReproductivoService.CrearServicioReproductivoAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetServicioReproductivo),
                new { id = resultado.ServicioReproductivo!.Id },
                resultado.ServicioReproductivo
            );
        }

        [HttpPut("{id}/actualizar")]
        public async Task<ActionResult<ServicioReproductivoDetalleDto>> ActualizarServicioReproductivo(
            int id,
            ActualizarServicioReproductivoDto dto)
        {
            var resultado = await _servicioReproductivoService.ActualizarServicioReproductivoAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.ServicioReproductivo);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/editar-admin")]
        public async Task<ActionResult<ServicioReproductivoDetalleDto>> EditarServicioReproductivoAdmin(
            int id,
            EditarServicioReproductivoAdminDto dto)
        {
            dto.RegistradoPorId = ObtenerUsuarioId();

            var resultado = await _servicioReproductivoService.EditarServicioReproductivoAdminAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.ServicioReproductivo);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarServicioReproductivo(int id)
        {
            var resultado = await _servicioReproductivoService.EliminarServicioReproductivoAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}