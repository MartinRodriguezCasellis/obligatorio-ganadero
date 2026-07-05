using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.DTOs.Especies;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EspeciesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EspeciesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<EspecieListadoDto>>> GetEspecies()
    {
        var especies = await _context.Especies
            .Select(e => new EspecieListadoDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Activo = e.Activo
            })
            .ToListAsync();

        return Ok(especies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EspecieListadoDto>> GetEspecie(int id)
    {
        var especie = await _context.Especies
            .Where(e => e.Id == id)
            .Select(e => new EspecieListadoDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Activo = e.Activo
            })
            .FirstOrDefaultAsync();

        if (especie == null)
        {
            return NotFound("Especie no encontrada.");
        }

        return Ok(especie);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<EspecieListadoDto>> CrearEspecie(CrearEspecieDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return BadRequest("El nombre de la especie es obligatorio.");
        }

        var existeEspecie = await _context.Especies
            .AnyAsync(e => e.Nombre == dto.Nombre);

        if (existeEspecie)
        {
            return BadRequest("Ya existe una especie con ese nombre.");
        }

        var especie = new Especie
        {
            Nombre = dto.Nombre,
            Activo = true
        };

        _context.Especies.Add(especie);
        await _context.SaveChangesAsync();

        var especieDto = new EspecieListadoDto
        {
            Id = especie.Id,
            Nombre = especie.Nombre,
            Activo = especie.Activo
        };

        return CreatedAtAction(nameof(GetEspecie), new { id = especie.Id }, especieDto);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<EspecieListadoDto>> ModificarEspecie(int id, ModificarEspecieDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return BadRequest("El nombre de la especie es obligatorio.");
        }

        var especie = await _context.Especies
            .FirstOrDefaultAsync(e => e.Id == id);

        if (especie == null)
        {
            return NotFound("Especie no encontrada.");
        }

        var existeOtraEspecieConEseNombre = await _context.Especies
            .AnyAsync(e => e.Nombre == dto.Nombre && e.Id != id);

        if (existeOtraEspecieConEseNombre)
        {
            return BadRequest("Ya existe otra especie con ese nombre.");
        }

        especie.Nombre = dto.Nombre;
        especie.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        var especieDto = new EspecieListadoDto
        {
            Id = especie.Id,
            Nombre = especie.Nombre,
            Activo = especie.Activo
        };

        return Ok(especieDto);
    }
}