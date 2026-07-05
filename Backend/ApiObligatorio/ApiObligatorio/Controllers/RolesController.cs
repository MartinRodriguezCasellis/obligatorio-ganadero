using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Roles;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly RolService _rolService;

        public RolesController(RolService rolService)
        {
            _rolService = rolService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RolDetalleDto>>> GetRoles()
        {
            return Ok(await _rolService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RolDetalleDto>> GetRol(int id)
        {
            RolDetalleDto? rol = await _rolService.ObtenerPorIdAsync(id);

            if (rol == null)
            {
                return NotFound("El rol no existe.");
            }

            return Ok(rol);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<RolDetalleDto>> CrearRol(CrearRolDto dto)
        {
            var resultado = await _rolService.CrearRolAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetRol),
                new { id = resultado.Rol!.Id },
                resultado.Rol
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RolDetalleDto>> ActualizarRol(int id, ActualizarRolDto dto)
        {
            var resultado = await _rolService.ActualizarRolAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Rol);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarRol(int id)
        {
            var resultado = await _rolService.EliminarRolAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}