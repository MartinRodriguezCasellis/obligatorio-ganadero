using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoGanadero.DTOS.Usuarios;
using ProyectoGanadero.Services;

namespace ProyectoGanadero.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<UsuarioDetalleDto>>> GetUsuarios()
        {
            return Ok(await _usuarioService.ObtenerTodosAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDetalleDto>> GetUsuario(int id)
        {
            UsuarioDetalleDto? usuario = await _usuarioService.ObtenerPorIdAsync(id);

            if (usuario == null)
            {
                return NotFound("El usuario no existe.");
            }

            return Ok(usuario);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<UsuarioDetalleDto>> CrearUsuario(CrearUsuarioDto dto)
        {
            var resultado = await _usuarioService.CrearUsuarioAsync(dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return CreatedAtAction(
                nameof(GetUsuario),
                new { id = resultado.Usuario!.Id },
                resultado.Usuario
            );
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioDetalleDto>> ActualizarUsuario(int id, ActualizarUsuarioDto dto)
        {
            var resultado = await _usuarioService.ActualizarUsuarioAsync(id, dto);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Usuario);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarUsuario(int id)
        {
            var resultado = await _usuarioService.EliminarUsuarioAsync(id);

            if (!resultado.Exito)
            {
                return BadRequest(resultado.Mensaje);
            }

            return Ok(resultado.Mensaje);
        }
    }
}